// Package tools holds the tools the model can call, and serves them over MCP.
//
// Each tool is described in <name>.jsonc (JSON with comments), so its words
// read the same on every platform. A tool written in Go runs everywhere; any
// other runs on the app, on the platforms its file lists, once the app has it.
package tools

import (
	"context"
	"embed"
	"encoding/json"
	"fmt"
	"io/fs"
	"slices"
	"strings"

	"github.com/modelcontextprotocol/go-sdk/mcp"
	"github.com/tailscale/hujson"

	"github.com/heyxenon/xenon/libxenon/network"
)

//go:embed *.jsonc
var files embed.FS

type entry struct {
	mcp.Tool
	Platforms []network.Platform `json:"platforms"`
	Small     bool               `json:"small"` // also offered to small models
}

var catalogue = load()

func load() []entry {
	names, err := fs.Glob(files, "*.jsonc")
	if err != nil {
		panic(err)
	}
	list := make([]entry, len(names))
	for i, name := range names {
		raw, err := files.ReadFile(name)
		if err != nil {
			panic(err)
		}
		if raw, err = hujson.Standardize(raw); err != nil {
			panic(fmt.Sprintf("%s: %v", name, err))
		}
		if err := json.Unmarshal(raw, &list[i]); err != nil {
			panic(fmt.Sprintf("%s: %v", name, err))
		}
		list[i].Name = strings.TrimSuffix(name, ".jsonc")
	}
	return list
}

// RunOnApp runs the named tool on the app and returns its result.
type RunOnApp func(ctx context.Context, name string, args map[string]any) (map[string]any, error)

// Server serves Go's tools and those of appNames that run on platform,
// which run runs on the app.
func Server(platform network.Platform, appNames []string, run RunOnApp, peers func(context.Context) ([]network.Peer, error)) (*mcp.Server, error) {
	for _, name := range appNames {
		if !slices.ContainsFunc(catalogue, func(e entry) bool { return e.Name == name }) {
			return nil, fmt.Errorf("no tool named %q", name)
		}
	}
	s := mcp.NewServer(&mcp.Implementation{Name: "xenon"}, nil)
	for _, e := range catalogue {
		t := e.Tool
		switch {
		case t.Name == "devices":
			mcp.AddTool(s, &t, devices(peers))
		case slices.Contains(e.Platforms, platform) && slices.Contains(appNames, t.Name):
			mcp.AddTool(s, &t, func(ctx context.Context, _ *mcp.CallToolRequest, args map[string]any) (*mcp.CallToolResult, any, error) {
				got, err := run(ctx, t.Name, args)
				return nil, got, err
			})
		}
	}
	return s, nil
}

// Small names the tools small models get.
func Small() []string {
	var names []string
	for _, e := range catalogue {
		if e.Small {
			names = append(names, e.Name)
		}
	}
	return names
}
