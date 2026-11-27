package accounts

import (
	"encoding/base64"
	"encoding/json"
	"fmt"
	"net/http"
	"net/http/httptest"
	"net/url"
	"sync"
	"testing"
	"time"
)

// issuer is a fake sign-in server that, like OpenAI's, makes a client for
// each sign-in and takes only the latest refresh token.
type issuer struct {
	*httptest.Server
	mu       sync.Mutex
	lifetime time.Duration // of the access tokens it gives
	refuse   bool          // every renewal
	renewals int
}

func newIssuer(t *testing.T) *issuer {
	i := &issuer{lifetime: 10 * time.Minute}
	routes := http.NewServeMux()
	routes.HandleFunc("GET /authorize", func(w http.ResponseWriter, r *http.Request) {
		q := r.URL.Query()
		back := q.Get("redirect_uri") + "?" + url.Values{"code": {"code-1"}, "state": {q.Get("state")}, "client_id": {"client-9"}}.Encode()
		http.Redirect(w, r, back, http.StatusFound)
	})
	routes.HandleFunc("POST /token", i.token)
	i.Server = httptest.NewServer(routes)
	t.Cleanup(i.Close)
	return i
}

func (i *issuer) token(w http.ResponseWriter, r *http.Request) {
	i.mu.Lock()
	defer i.mu.Unlock()
	r.ParseForm()
	w.Header().Set("Content-Type", "application/json")
	if r.Form.Get("grant_type") == "refresh_token" {
		if i.refuse || r.Form.Get("refresh_token") != fmt.Sprintf("refresh-%d", i.renewals) {
			w.WriteHeader(http.StatusBadRequest)
			json.NewEncoder(w).Encode(map[string]string{"error": "invalid_grant"})
			return
		}
		i.renewals++
	}
	claims, _ := json.Marshal(map[string]string{"email": "a@b.c"})
	json.NewEncoder(w).Encode(map[string]any{
		"access_token":  fmt.Sprintf("access-%d", i.renewals),
		"refresh_token": fmt.Sprintf("refresh-%d", i.renewals),
		"token_type":    "Bearer",
		"expires_in":    i.lifetime.Seconds(),
		"scope":         "openid email use.plan",
		"id_token":      "header." + base64.RawURLEncoding.EncodeToString(claims) + ".signature",
	})
}

func (i *issuer) set(lifetime time.Duration, refuse bool) {
	i.mu.Lock()
	defer i.mu.Unlock()
	i.lifetime, i.refuse = lifetime, refuse
}

func (i *issuer) provider() Provider {
	return Provider{ID: "plan", Name: "Plan", SignIn: SignIn{
		AuthorizeURL:    i.URL + "/authorize",
		TokenURL:        i.URL + "/token",
		Scopes:          []string{"openid", "email", "use.plan"},
		CallbackPath:    "/auth/callback",
		ClientPerSignIn: true,
		PlanScope:       "use.plan",
	}}
}

// app opens pages the way a browser does, following the sign-in's redirect
// back to the callback, and keeps secrets in memory.
type app struct {
	mu      sync.Mutex
	secrets map[string]string
	heard   []Status
}

func (a *app) OpenURL(page string) error {
	go http.Get(page)
	return nil
}

func (a *app) Secret(name string) (string, error) {
	a.mu.Lock()
	defer a.mu.Unlock()
	return a.secrets[name], nil
}

func (a *app) SetSecret(name, secret string) error {
	a.mu.Lock()
	defer a.mu.Unlock()
	a.secrets[name] = secret
	return nil
}

func (a *app) changed(s Status) {
	a.mu.Lock()
	defer a.mu.Unlock()
	a.heard = append(a.heard, s)
}

func (a *app) open(i *issuer) *Account {
	return Open([]Provider{i.provider()}, a, a.changed)[0]
}

func accessToken(t *testing.T, a *Account) string {
	t.Helper()
	token, err := a.Token()
	if err != nil {
		t.Fatal(err)
	}
	return token.AccessToken
}

// TestTokenRenewal checks that a token is renewed within five minutes of
// running out, the new refresh token is kept, and a refused renewal signs
// out.
func TestTokenRenewal(t *testing.T) {
	i := newIssuer(t)
	i.set(4*time.Minute, false)
	a := &app{secrets: map[string]string{}}
	account := a.open(i)
	if s, err := account.SignIn(t.Context()); err != nil || s.Email != "a@b.c" {
		t.Fatalf("signing in got %+v, %v", s, err)
	}

	i.set(10*time.Minute, false)
	if got := accessToken(t, account); got != "access-1" {
		t.Fatalf("a token with four minutes left gave %q, want it renewed to access-1", got)
	}
	if got := accessToken(t, account); got != "access-1" {
		t.Fatalf("a token with ten minutes left gave %q, want it kept", got)
	}

	reopened := a.open(i)
	if got := accessToken(t, reopened); got != "access-2" {
		t.Fatalf("after opening again got %q, want access-2 from the kept refresh token", got)
	}

	i.set(10*time.Minute, true)
	refused := a.open(i)
	if _, err := refused.Token(); err == nil {
		t.Fatal("a refused renewal gave a token")
	}
	if s := refused.Status(); s.Email != "" || s.Problem == nil {
		t.Fatalf("after a refused renewal the account is %+v, want signed out with the problem", s)
	}
	if last := a.heard[len(a.heard)-1]; last.Email != "" || last.Problem == nil {
		t.Fatalf("the app last heard %+v, want signed out with the problem", last)
	}
}
