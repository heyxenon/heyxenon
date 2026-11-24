package tools

import (
	"context"

	"github.com/modelcontextprotocol/go-sdk/mcp"

	"github.com/heyxenon/xenon/libxenon/network"
)

type deviceList struct {
	Devices []device `json:"devices"`
}

type device struct {
	Name   string `json:"name"`
	Online bool   `json:"online"`
	network.State
}

// devices lists the other devices in this network.
func devices(s *mcp.Server, peers func(context.Context) ([]network.Peer, error)) {
	mcp.AddTool(s, &mcp.Tool{
		Name:        "devices",
		Description: "List the other devices in this network: name, whether it is online, and what it is. Use it for any question about the person's devices.",
	}, func(ctx context.Context, _ *mcp.CallToolRequest, _ struct{}) (*mcp.CallToolResult, deviceList, error) {
		found, err := peers(ctx)
		if err != nil {
			return nil, deviceList{}, err
		}
		list := deviceList{Devices: make([]device, 0, len(found))}
		for _, p := range found {
			list.Devices = append(list.Devices, device{Name: p.Name, Online: p.Online, State: p.State})
		}
		return nil, list, nil
	})
}
