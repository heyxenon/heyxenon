// Package tools holds the tools the model can call, one per file.
package tools

import (
	"context"

	"google.golang.org/adk/v2/agent"
	"google.golang.org/adk/v2/tool"
	"google.golang.org/adk/v2/tool/functiontool"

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

// Devices lists the other devices in this network.
func Devices(peers func(context.Context) ([]network.Peer, error)) (tool.Tool, error) {
	return functiontool.New(functiontool.Config{
		Name:        "devices",
		Description: "List the other devices in this network: name, whether it is online, and what it is. Use it for any question about the person's devices.",
	}, func(ctx agent.Context, _ struct{}) (deviceList, error) {
		found, err := peers(ctx)
		if err != nil {
			return deviceList{}, err
		}
		list := deviceList{Devices: make([]device, 0, len(found))}
		for _, p := range found {
			list.Devices = append(list.Devices, device{Name: p.Name, Online: p.Online, State: p.State})
		}
		return list, nil
	})
}
