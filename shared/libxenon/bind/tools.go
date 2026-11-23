package bind

import (
	"context"
	"errors"

	"google.golang.org/adk/v2/tool"

	"github.com/heyxenon/xenon/libxenon/network"
	"github.com/heyxenon/xenon/libxenon/tools"
)

func (x *Xenon) tools(appNames []string) ([]tool.Tool, error) {
	devices, err := tools.Devices(x.peers)
	if err != nil {
		return nil, err
	}
	app, err := tools.App(appNames, x.runOnApp)
	if err != nil {
		return nil, err
	}
	return append(app, devices), nil
}

func (x *Xenon) peers(ctx context.Context) ([]network.Peer, error) {
	x.mu.Lock()
	node := x.net
	x.mu.Unlock()
	if node == nil {
		return nil, errors.New("not on the network yet")
	}
	return node.Peers(ctx)
}
