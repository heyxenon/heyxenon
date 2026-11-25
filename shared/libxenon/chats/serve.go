package chats

import (
	"context"
	"encoding/json"
	"net/http"
	"strings"
	"time"

	"github.com/heyxenon/xenon/libxenon/network"
)

// Handler answers the other devices of the network, who reach it on
// /chats/. Only the network's own devices get this far.
//
//	GET  /chats                   summarizes every chat (Summary)
//	GET  /chats/{chat}/events     gives the chat's events from ?since= on
//	POST /chats/{chat}/news       takes news of the caller's chat (News)
//	POST /chats/{chat}/step       takes a step of the caller's running turn
//	POST /chats/{chat}/messages   takes a message for a chat this device runs (Handoff)
//	POST /chats/{chat}/stop       stops the chat's turn
//	DELETE /chats/{chat}/queue/{message} takes a message off the chat's queue
//	POST /chats/pull              catches up with the caller now
func (c *Chats) Handler() http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /chats", c.serveSummaries)
	mux.HandleFunc("GET /chats/{chat}/events", c.serveEvents)
	mux.HandleFunc("POST /chats/{chat}/news", c.serveNews)
	mux.HandleFunc("POST /chats/{chat}/step", c.serveStep)
	mux.HandleFunc("POST /chats/{chat}/messages", c.serveMessage)
	mux.HandleFunc("POST /chats/{chat}/stop", c.serveStop)
	mux.HandleFunc("DELETE /chats/{chat}/queue/{message}", c.serveUnqueue)
	mux.HandleFunc("POST /chats/pull", c.servePull)
	return mux
}

func (c *Chats) serveSummaries(w http.ResponseWriter, r *http.Request) {
	all, err := c.summaries(r.Context())
	answer(w, all, err)
}

func (c *Chats) serveEvents(w http.ResponseWriter, r *http.Request) {
	var since time.Time
	if s := r.URL.Query().Get("since"); s != "" {
		var err error
		if since, err = time.Parse(time.RFC3339Nano, s); err != nil {
			http.Error(w, err.Error(), http.StatusBadRequest)
			return
		}
	}
	events, err := c.eventsSince(r.Context(), r.PathValue("chat"), since)
	answer(w, events, err)
}

func (c *Chats) serveNews(w http.ResponseWriter, r *http.Request) {
	var news News
	if err := decode(w, r, &news); err != nil || news.Summary.Chat != r.PathValue("chat") {
		http.Error(w, "That isn't news of this chat.", http.StatusBadRequest)
		return
	}
	ctx, cancel := detached(r)
	defer cancel()
	answer(w, struct{}{}, c.hear(ctx, network.Caller(r), news))
}

func (c *Chats) serveStep(w http.ResponseWriter, r *http.Request) {
	var s relayedStep
	if err := decode(w, r, &s); err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
		return
	}
	c.takeStep(r.Context(), r.PathValue("chat"), network.Caller(r), s)
	answer(w, struct{}{}, nil)
}

func (c *Chats) serveMessage(w http.ResponseWriter, r *http.Request) {
	var h Handoff
	if err := decode(w, r, &h); err != nil || h.Message.Chat != r.PathValue("chat") ||
		h.Message.ID == "" || strings.TrimSpace(h.Message.Text) == "" {
		http.Error(w, "That isn't a message for this chat.", http.StatusBadRequest)
		return
	}
	answered, err := c.receive(r.Context(), network.Caller(r), h)
	answer(w, answered, err)
}

func (c *Chats) serveStop(w http.ResponseWriter, r *http.Request) {
	c.stopHere(r.PathValue("chat"))
	answer(w, struct{}{}, nil)
}

func (c *Chats) serveUnqueue(w http.ResponseWriter, r *http.Request) {
	answer(w, struct{}{}, c.unqueueHere(r.Context(), r.PathValue("chat"), r.PathValue("message")))
}

func (c *Chats) servePull(w http.ResponseWriter, r *http.Request) {
	ctx, cancel := detached(r)
	defer cancel()
	answer(w, struct{}{}, c.pullFrom(ctx, network.Caller(r)))
}

// detached is a context for catching up with the caller of r that lasts
// even if the caller stops waiting, so a catch-up isn't cut off halfway.
func detached(r *http.Request) (context.Context, context.CancelFunc) {
	return context.WithTimeout(context.WithoutCancel(r.Context()), catchUpWait)
}

// maxBody bounds what a peer sends in one call: news, a step or a message.
const maxBody = 1 << 20

// decode reads r's JSON body into v, if it isn't over maxBody.
func decode(w http.ResponseWriter, r *http.Request, v any) error {
	return json.NewDecoder(http.MaxBytesReader(w, r.Body, maxBody)).Decode(v)
}

// answer writes v as JSON, or err.
func answer(w http.ResponseWriter, v any, err error) {
	if err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}
	json.NewEncoder(w).Encode(v)
}
