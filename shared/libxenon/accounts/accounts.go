// Package accounts signs this device in to the person's subscription
// accounts, such as ChatGPT, so xenon thinks with their plan instead of an
// API key.
package accounts

import (
	"context"
	"crypto/rand"
	"encoding/base64"
	"encoding/json"
	"errors"
	"fmt"
	"io"
	"log"
	"net"
	"net/http"
	"net/url"
	"slices"
	"strings"
	"sync"
	"time"

	"github.com/google/uuid"
	"golang.org/x/oauth2"
)

const (
	signInTime = 5 * time.Minute
	renewEarly = 5 * time.Minute // so a long reply doesn't outlive its token
)

// Provider is a service the person signs in to with their own account.
type Provider struct {
	ID     string    `json:"id"`   // the model provider it is, e.g. "chatgpt"
	Name   string    `json:"name"` // shown to the person, e.g. "ChatGPT"
	SignIn SignIn    `json:"signIn"`
	API    API       `json:"api"`
	Models ModelList `json:"models"`
}

// SignIn is how the person signs in to a provider.
type SignIn struct {
	AuthorizeURL string   `json:"authorizeUrl"`
	TokenURL     string   `json:"tokenUrl"`
	RevokeURL    string   `json:"revokeUrl"` // where signing out ends the sign-in, if set
	ClientID     string   `json:"clientId"`
	Scopes       []string `json:"scopes"`
	CallbackPort int      `json:"callbackPort"` // where the browser comes back to, on 127.0.0.1
	CallbackPath string   `json:"callbackPath"`

	AuthorizeParams map[string]string `json:"authorizeParams"` // for the sign-in page
	TokenParams     map[string]string `json:"tokenParams"`     // for trading the code for tokens
	// DeviceParam, if set, names this device to the provider, the same at
	// every sign-in.
	DeviceParam string `json:"deviceParam"`
	// ClientPerSignIn means the provider makes a client for each sign-in and
	// names it in the callback's client_id.
	ClientPerSignIn bool `json:"clientPerSignIn"`
	// PlanScope, if set, is the scope that lets xenon use the plan, which the
	// sign-in must grant.
	PlanScope string `json:"planScope"`
}

// API is how a provider's models are called with the sign-in.
type API struct {
	BaseURL       string         `json:"baseUrl"`       // the API the tokens are for
	Style         string         `json:"style"`         // "responses" or "completions", as catwalk names them
	Catalog       string         `json:"catalog"`       // the catwalk provider that lists the models, with their context windows
	RequestFields map[string]any `json:"requestFields"` // set on every request
	StreamOnly    bool           `json:"streamOnly"`    // the API takes only streamed requests
}

// ModelList is where the models an account offers are listed: URL answers
// a GET with the sign-in's token with JSON such as {"data":[{"id":"…"}]}.
type ModelList struct {
	URL   string            `json:"url"`
	List  string            `json:"list"`  // the field holding the list, e.g. "data"
	ID    string            `json:"id"`    // each model's field holding its ID, e.g. "id"
	Where map[string]string `json:"where"` // fields a model must have to be offered, e.g. {"visibility":"list"}
}

// App is what signing in needs from the app.
type App interface {
	// OpenURL shows the sign-in page in a browser.
	OpenURL(url string) error
	// Secret returns what SetSecret kept under name, or "" if nothing is.
	Secret(name string) (string, error)
	// SetSecret keeps secret under name where only this app can read it.
	SetSecret(name, secret string) error
}

// Status is an account as the app shows it: who is signed in, if anyone,
// and why the last sign-in or renewal failed, if it did.
type Status struct {
	Provider string `json:"provider"`
	Name     string `json:"name"`
	Email    string `json:"email,omitempty"`
	Problem  string `json:"problem,omitempty"`
}

// kept is a sign-in as the app keeps it.
type kept struct {
	DeviceID string `json:"deviceId"` // for SignIn.DeviceParam
	Email    string `json:"email,omitempty"`
	ClientID string `json:"clientId,omitempty"`
	Refresh  string `json:"refresh,omitempty"` // "" while signed out
}

// Account is this device's sign-in to one provider, and a token source for
// its API.
type Account struct {
	Provider Provider

	app     App
	changed func(Status)
	web     *http.Client

	signing sync.Mutex // one sign-in at a time, as each listens on the callback port

	mu      sync.Mutex // guards the fields below, and is held through a renewal
	kept    kept
	token   *oauth2.Token      // the access token, nil until it is first needed
	problem string             // why the last sign-in or renewal failed
	cancel  context.CancelFunc // ends the sign-in under way
}

// Open opens an account for each provider as the app keeps it, telling
// changed of every sign-in, sign-out and failure.
func Open(providers []Provider, app App, changed func(Status)) []*Account {
	var opened []*Account
	for _, p := range providers {
		a := &Account{Provider: p, app: app, changed: changed, web: &http.Client{Timeout: 30 * time.Second}}
		saved, err := app.Secret(a.secretName())
		if err == nil && saved != "" {
			err = json.Unmarshal([]byte(saved), &a.kept)
		}
		if err != nil {
			log.Printf("accounts: the %s sign-in can't be read, so it starts signed out: %v", p.Name, err)
			a.kept = kept{}
		}
		opened = append(opened, a)
	}
	return opened
}

// secretName is what the app keeps the sign-in under.
func (a *Account) secretName() string {
	return "account." + a.Provider.ID
}

// Status says who is signed in.
func (a *Account) Status() Status {
	a.mu.Lock()
	defer a.mu.Unlock()
	return a.status()
}

// status is Status for a caller that holds mu.
func (a *Account) status() Status {
	s := Status{Provider: a.Provider.ID, Name: a.Provider.Name, Problem: a.problem}
	if a.kept.Refresh != "" {
		s.Email = a.kept.Email
	}
	return s
}

// SignIn has the person sign in in the browser, after ending any sign-in
// under way, and gives up after five minutes or on Cancel.
func (a *Account) SignIn(ctx context.Context) (Status, error) {
	a.Cancel()
	a.signing.Lock()
	defer a.signing.Unlock()
	ctx, cancel := context.WithTimeout(ctx, signInTime)
	defer cancel()
	a.mu.Lock()
	a.cancel = cancel
	deviceID := a.kept.DeviceID
	a.mu.Unlock()
	if deviceID == "" {
		deviceID = "urn:uuid:" + uuid.NewString()
	}

	k, token, err := a.signIn(ctx, deviceID)
	a.mu.Lock()
	if err == nil {
		err = a.keep(k)
	}
	if err == nil {
		a.token, a.problem = token, ""
	} else {
		a.problem = err.Error()
	}
	status := a.status()
	a.mu.Unlock()
	a.changed(status)
	return status, err
}

// signIn runs the sign-in in the browser and returns what to keep of it,
// with its first access token.
func (a *Account) signIn(ctx context.Context, deviceID string) (kept, *oauth2.Token, error) {
	s, name := a.Provider.SignIn, a.Provider.Name
	listener, err := net.Listen("tcp", fmt.Sprintf("127.0.0.1:%d", s.CallbackPort))
	if err != nil {
		return kept{}, nil, fmt.Errorf("Another app is using the port %s signs in through. Close it and try again.", name)
	}
	redirect := "http://" + listener.Addr().String() + s.CallbackPath
	verifier, state := oauth2.GenerateVerifier(), rand.Text()
	asked := []oauth2.AuthCodeOption{oauth2.S256ChallengeOption(verifier)}
	for param, value := range s.AuthorizeParams {
		asked = append(asked, oauth2.SetAuthURLParam(param, value))
	}
	if s.DeviceParam != "" {
		asked = append(asked, oauth2.SetAuthURLParam(s.DeviceParam, deviceID))
	}
	page := a.oauth(s.ClientID, redirect).AuthCodeURL(state, asked...)
	answer, err := a.callback(ctx, listener, page)
	switch {
	case err != nil:
		return kept{}, nil, err
	case answer.Get("state") != state:
		return kept{}, nil, errors.New("That sign-in didn't come from xenon. Try again.")
	case answer.Has("error"):
		return kept{}, nil, fmt.Errorf("%s sign-in was cancelled.", name)
	}

	clientID := s.ClientID
	if s.ClientPerSignIn {
		clientID = answer.Get("client_id")
	}
	traded := []oauth2.AuthCodeOption{oauth2.VerifierOption(verifier)}
	for param, value := range s.TokenParams {
		traded = append(traded, oauth2.SetAuthURLParam(param, value))
	}
	ctx = context.WithValue(ctx, oauth2.HTTPClient, a.web)
	token, err := a.oauth(clientID, redirect).Exchange(ctx, answer.Get("code"), traded...)
	if err != nil {
		return kept{}, nil, fmt.Errorf("%s didn't finish signing in: %w", name, err)
	}
	scope, _ := token.Extra("scope").(string)
	if s.PlanScope != "" && !slices.Contains(strings.Fields(scope), s.PlanScope) {
		return kept{}, nil, fmt.Errorf("%s didn't let xenon use your plan.", name)
	}
	email := emailOf(token)
	if email == "" {
		return kept{}, nil, fmt.Errorf("%s didn't say who signed in. Try again.", name)
	}
	return kept{DeviceID: deviceID, Email: email, ClientID: clientID, Refresh: token.RefreshToken}, token, nil
}

// callback shows page in the browser and waits for the browser to come back
// to listener, which it closes, with the sign-in's answer.
func (a *Account) callback(ctx context.Context, listener net.Listener, page string) (url.Values, error) {
	answers := make(chan url.Values, 1)
	routes := http.NewServeMux()
	routes.HandleFunc("GET "+a.Provider.SignIn.CallbackPath, func(w http.ResponseWriter, r *http.Request) {
		io.WriteString(w, "You can go back to xenon now.")
		select {
		case answers <- r.URL.Query():
		default: // the page was loaded again
		}
	})
	server := &http.Server{Handler: routes}
	go server.Serve(listener)
	defer server.Close()

	if err := a.app.OpenURL(page); err != nil {
		return nil, fmt.Errorf("The %s sign-in page couldn't open: %w", a.Provider.Name, err)
	}
	select {
	case answer := <-answers:
		return answer, nil
	case <-ctx.Done():
		return nil, fmt.Errorf("%s sign-in was cancelled.", a.Provider.Name)
	}
}

// emailOf reads the email from token's ID token without checking its
// signature, which OpenID Connect allows for a token straight from the token
// endpoint over TLS (Core 3.1.3.7).
func emailOf(token *oauth2.Token) string {
	idToken, _ := token.Extra("id_token").(string)
	parts := strings.Split(idToken, ".")
	if len(parts) != 3 {
		return ""
	}
	payload, err := base64.RawURLEncoding.DecodeString(parts[1])
	if err != nil {
		return ""
	}
	var claims struct{ Email string }
	json.Unmarshal(payload, &claims)
	return claims.Email
}

// Cancel ends the sign-in under way, if any.
func (a *Account) Cancel() {
	a.mu.Lock()
	defer a.mu.Unlock()
	if a.cancel != nil {
		a.cancel()
	}
}

// Token returns an access token for the API, renewing it within five minutes
// of running out and signing out if the provider refuses.
func (a *Account) Token() (*oauth2.Token, error) {
	a.mu.Lock()
	signedIn := a.kept.Refresh != ""
	token, err := a.fresh()
	status := a.status()
	a.mu.Unlock()
	if signedIn && status.Email == "" {
		a.changed(status)
	}
	return token, err
}

// fresh is Token for a caller that holds mu, so renewals never overlap: each
// replaces the refresh token the next one needs.
func (a *Account) fresh() (*oauth2.Token, error) {
	name := a.Provider.Name
	if a.kept.Refresh == "" {
		return nil, fmt.Errorf("Sign in with %s first.", name)
	}
	if a.token != nil && time.Until(a.token.Expiry) > renewEarly {
		return a.token, nil
	}
	// With no access token, the token source renews at once.
	expired := &oauth2.Token{RefreshToken: a.kept.Refresh}
	ctx := context.WithValue(context.Background(), oauth2.HTTPClient, a.web)
	renewed, err := a.oauth(a.kept.ClientID, "").TokenSource(ctx, expired).Token()
	var refused *oauth2.RetrieveError
	if errors.As(err, &refused) && refused.ErrorCode == "invalid_grant" {
		a.forget()
		a.problem = fmt.Sprintf("%s signed xenon out. Sign in with %s again.", name, name)
		return nil, errors.New(a.problem)
	}
	if err != nil {
		return nil, err
	}
	k := a.kept
	k.Refresh = renewed.RefreshToken // the provider may have replaced it
	if err := a.keep(k); err != nil {
		return nil, err
	}
	a.token = renewed
	return renewed, nil
}

// SignOut forgets the sign-in here and asks the provider to end it, saying so
// in the error if it can't be reached.
func (a *Account) SignOut() error {
	a.mu.Lock()
	old := a.kept
	err := a.forget()
	if err == nil {
		a.problem = ""
	}
	status := a.status()
	a.mu.Unlock()
	if err != nil {
		return err
	}
	a.changed(status)
	if old.Refresh != "" && a.revoke(old) != nil {
		name := a.Provider.Name
		return fmt.Errorf("Signed out here, but %s couldn't be reached to end the sign-in. You can also disconnect xenon in %s's settings.", name, name)
	}
	return nil
}

// Models lists the IDs of the models the account offers.
func (a *Account) Models(ctx context.Context) ([]string, error) {
	token, err := a.Token()
	if err != nil {
		return nil, err
	}
	list := a.Provider.Models
	req, err := http.NewRequestWithContext(ctx, http.MethodGet, list.URL, nil)
	if err != nil {
		return nil, err
	}
	token.SetAuthHeader(req)
	failed := fmt.Errorf("Couldn't get your %s models.", a.Provider.Name)
	res, err := a.web.Do(req)
	if err != nil {
		return nil, failed
	}
	defer res.Body.Close()
	var answer map[string]any
	if res.StatusCode != http.StatusOK || json.NewDecoder(res.Body).Decode(&answer) != nil {
		return nil, failed
	}
	listed, _ := answer[list.List].([]any)
	var ids []string
	for _, item := range listed {
		model, _ := item.(map[string]any)
		if id, ok := model[list.ID].(string); ok && id != "" && has(model, list.Where) {
			ids = append(ids, id)
		}
	}
	return ids, nil
}

// has says whether model has each of fields.
func has(model map[string]any, fields map[string]string) bool {
	for field, value := range fields {
		if model[field] != value {
			return false
		}
	}
	return true
}

// oauth is the provider's sign-in as clientID.
func (a *Account) oauth(clientID, redirect string) *oauth2.Config {
	s := a.Provider.SignIn
	return &oauth2.Config{
		ClientID: clientID,
		Endpoint: oauth2.Endpoint{
			AuthURL:   s.AuthorizeURL,
			TokenURL:  s.TokenURL,
			AuthStyle: oauth2.AuthStyleInParams, // the client has no secret
		},
		RedirectURL: redirect,
		Scopes:      s.Scopes,
	}
}

// keep has the app keep k and makes it the sign-in; the caller holds mu.
func (a *Account) keep(k kept) error {
	body, _ := json.Marshal(k)
	if err := a.app.SetSecret(a.secretName(), string(body)); err != nil {
		return fmt.Errorf("xenon couldn't keep the %s sign-in on this device: %w", a.Provider.Name, err)
	}
	a.kept = k
	return nil
}

// forget signs this device out but keeps its device ID; the caller holds mu.
func (a *Account) forget() error {
	a.token = nil
	return a.keep(kept{DeviceID: a.kept.DeviceID})
}

// revoke asks the provider to end the sign-in k, so its refresh token stops
// working.
func (a *Account) revoke(k kept) error {
	endpoint := a.Provider.SignIn.RevokeURL
	if endpoint == "" {
		return nil
	}
	res, err := a.web.PostForm(endpoint, url.Values{
		"token":           {k.Refresh},
		"token_type_hint": {"refresh_token"},
		"client_id":       {k.ClientID},
	})
	if err != nil {
		return err
	}
	res.Body.Close()
	if res.StatusCode != http.StatusOK {
		return errors.New(res.Status)
	}
	return nil
}
