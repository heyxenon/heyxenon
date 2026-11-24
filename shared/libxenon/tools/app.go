package tools

import (
	"context"
	"embed"
	"encoding/json"
	"fmt"

	"github.com/modelcontextprotocol/go-sdk/mcp"
	"github.com/tailscale/hujson"
)

// Each tool an app runs is described in <name>.jsonc (JSON with comments).
// Go owns the words, so they read the same on every platform; apps only
// name the tools they run.
//
//go:embed *.jsonc
var described embed.FS

// RunOnApp runs the named tool on the app and returns its result.
type RunOnApp func(ctx context.Context, name string, args map[string]any) (map[string]any, error)

// app adds the tools with these names, each run by run.
func app(s *mcp.Server, names []string, run RunOnApp) error {
	for _, name := range names {
		raw, err := described.ReadFile(name + ".jsonc")
		if err != nil {
			return fmt.Errorf("no tool named %q", name)
		}
		raw, err = hujson.Standardize(raw)
		if err != nil {
			return fmt.Errorf("%s.jsonc: %w", name, err)
		}
		t := &mcp.Tool{Name: name}
		if err := json.Unmarshal(raw, t); err != nil {
			return fmt.Errorf("%s.jsonc: %w", name, err)
		}
		mcp.AddTool(s, t, func(ctx context.Context, _ *mcp.CallToolRequest, args map[string]any) (*mcp.CallToolResult, any, error) {
			got, err := run(ctx, name, args)
			return nil, got, err
		})
	}
	return nil
}
