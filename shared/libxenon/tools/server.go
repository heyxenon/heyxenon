// Package tools holds the tools the model can call, one per file, and
// serves them over MCP.
package tools

import (
	"context"

	"github.com/modelcontextprotocol/go-sdk/mcp"

	"github.com/heyxenon/xenon/libxenon/network"
)

// Server serves Go's tools and the app's tools with these names, which run
// runs on the app.
func Server(appNames []string, run RunOnApp, peers func(context.Context) ([]network.Peer, error)) (*mcp.Server, error) {
	s := mcp.NewServer(&mcp.Implementation{Name: "xenon"}, nil)
	devices(s, peers)
	if err := app(s, appNames, run); err != nil {
		return nil, err
	}
	return s, nil
}
