package bind

import (
	"cmp"
	"encoding/json"
	"errors"

	"github.com/heyxenon/xenon/libxenon/chats"
	"github.com/heyxenon/xenon/libxenon/network"
	"github.com/heyxenon/xenon/libxenon/thinking"
)

// whoAnswers is who answers the chats this device would answer itself: the
// device ThinkOn names, if any, else this device's own model.
type whoAnswers struct {
	thinking.Model
	ThinkOn string `json:"thinkOn"`
}

// useModel takes who answers from now on, e.g.
// {"provider":"anthropic","name":"claude-opus-5-5","key":"…"},
// {"thinkOn":"mac"}, or {} for nobody. A turn already running ends with the
// model it began with. When the model can't be used, it fails and who
// answered before still does.
func (x *Xenon) useModel(args string) (string, error) {
	var who whoAnswers
	if err := json.Unmarshal([]byte(args), &who); err != nil {
		return "", err
	}
	var agent *thinking.Agent
	if who.Name != "" {
		var err error
		if agent, err = x.newAgent(who.Model); err != nil {
			return "", err
		}
	}
	x.mu.Lock()
	x.agent, x.agentErr, x.thinkOn = agent, nil, who.ThinkOn
	x.mu.Unlock()
	x.setState(func(s *network.State) { s.Model = who.Name })
	x.chats.AgentChanged()
	return "{}", nil
}

// thinker is this device's agent, or why it has none.
func (x *Xenon) thinker() (chats.Agent, error) {
	x.mu.Lock()
	defer x.mu.Unlock()
	if x.agent == nil {
		return nil, cmp.Or(x.agentErr, errors.New("no model configured"))
	}
	return x.agent, nil
}

// thinksOn names the device that answers the chats this one would, or "".
func (x *Xenon) thinksOn() string {
	x.mu.Lock()
	defer x.mu.Unlock()
	return x.thinkOn
}
