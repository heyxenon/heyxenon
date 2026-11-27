package bind

import (
	"cmp"
	"encoding/json"
	"errors"

	"github.com/heyxenon/xenon/libxenon/chats"
	"github.com/heyxenon/xenon/libxenon/network"
	"github.com/heyxenon/xenon/libxenon/thinking"
)

// useModel takes the model this device answers with from now on, e.g.
// {"provider":"anthropic","name":"claude-opus-5-5","key":"…"}, or {} for
// none. A turn already running ends with the model it began with. When the
// model can't be used, it fails and the model before stays.
func (x *Xenon) useModel(args string) (string, error) {
	var m thinking.Model
	if err := json.Unmarshal([]byte(args), &m); err != nil {
		return "", err
	}
	var agent *thinking.Agent
	if m.Name != "" {
		var err error
		if agent, err = x.newAgent(m); err != nil {
			return "", err
		}
	}
	x.mu.Lock()
	x.agent, x.agentErr = agent, nil
	x.mu.Unlock()
	x.setState(func(s *network.State) { s.Model = m.Name })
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
