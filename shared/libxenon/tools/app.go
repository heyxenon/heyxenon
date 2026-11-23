package tools

import (
	"context"
	"embed"
	"encoding/json"
	"fmt"

	"github.com/google/jsonschema-go/jsonschema"
	"github.com/tailscale/hujson"
	"google.golang.org/adk/v2/agent"
	"google.golang.org/adk/v2/tool"
	"google.golang.org/adk/v2/tool/functiontool"
)

// Each tool an app runs is described in <name>.jsonc (JSON with comments).
// Go owns the words, so they read the same on every platform; apps only
// name the tools they run.
//
//go:embed *.jsonc
var described embed.FS

// RunOnApp runs the named tool on the app and returns its result.
type RunOnApp func(ctx context.Context, name string, args map[string]any) (map[string]any, error)

// App returns the tools with these names, each run by run.
func App(names []string, run RunOnApp) ([]tool.Tool, error) {
	list := make([]tool.Tool, 0, len(names))
	for _, name := range names {
		raw, err := described.ReadFile(name + ".jsonc")
		if err != nil {
			return nil, fmt.Errorf("no tool named %q", name)
		}
		raw, err = hujson.Standardize(raw)
		if err != nil {
			return nil, fmt.Errorf("%s.jsonc: %w", name, err)
		}
		var t struct {
			Description string             `json:"description"`
			InputSchema *jsonschema.Schema `json:"inputSchema"`
		}
		if err := json.Unmarshal(raw, &t); err != nil {
			return nil, fmt.Errorf("%s.jsonc: %w", name, err)
		}
		tl, err := functiontool.New(functiontool.Config{Name: name, Description: t.Description, InputSchema: t.InputSchema},
			func(ctx agent.Context, args map[string]any) (map[string]any, error) { return run(ctx, name, args) })
		if err != nil {
			return nil, err
		}
		list = append(list, tl)
	}
	return list, nil
}
