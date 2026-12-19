# Architecture

xenon is one Go library, [xenon-core](https://github.com/heyxenon/xenon-core), inside a native app on each platform, with every device of one person on one private network.

```
 phone            watch            laptop           TV
 ┌──────────┐     ┌──────────┐     ┌──────────┐     ┌──────────┐
 │ app (UI, │     │ app      │     │ app      │     │ app      │
 │ OS tools)│     │          │     │          │     │          │
 │ libxenon │     │ WatchCore│     │ libxenon │     │ libxenon │
 └────┬─────┘     └────┬─────┘     └────┬─────┘     └────┬─────┘
      └───────── one private network (Tailscale, Headscale) ──────┘
                                    │
                         model: cloud provider or on device
```

## The apps and the core

Each app draws the screens and does what only its OS allows: accessibility, notifications, screen capture, Bluetooth. Everything else is the same Go code on every device: the network, the chats, the tools, plugins, voice, screen sharing and the model calls.

The app and the core talk through one door (`libxenon/bind`): the app calls `Call(name, json)` and hears `Host.Event(topic, json)`. The library is built in with gomobile on Android and Apple, as a C library on Windows, and as a `xenon-stdio` process on Linux. Go can't build for watchOS, so the Apple Watch carries its own network core in Rust (`WatchCore` in xenon-apple).

Words, icons, colours, logo and font live once in `core/common/`, and a generator writes them into Kotlin, Swift and C# at build time, so every app reads and looks the same.

## The network

- Each device runs a Tailscale node inside the app (tsnet), joined to a Headscale server. Every device of one person is on one network, and nothing outside it can reach them.
- A device joins by signing in through the browser. A device with no browser, such as a watch or TV, shows a six-digit code that the person types on a device already in the network; the `xenon-join` server signs it in.
- An Apple Watch can make only HTTPS requests, so `xenon-relay` carries its connections. The relay only pipes bytes the watch encrypts end to end.
- Every two devices that are online keep one WebSocket open. Changes (a device's state, a chat's progress) go over it the moment they happen. Calls that ask and wait for an answer stay plain HTTP, inside the network only.

The server addresses are in `libxenon/xenon.jsonc`. To run your own network, run Headscale and the servers in `libxenon/cmd/`, and change the addresses before you build.

## Chats

Chats belong to the network, not to one device. Every device keeps a copy of every chat, and any device can send to any chat. One turn runs on one device at a time; if that device can't be reached within 10 seconds, the sender takes the chat on. The person chooses which device answers chats: that device runs the model.

## The model

`libxenon/thinking` runs one model with the device's tools, through Google's ADK. It can be:

- a cloud model with the person's API key, or an endpoint such as Ollama or LM Studio;
- a subscription the person already pays for, signed in through the browser (`libxenon/providers`);
- a model on the device, run by `llama-server` (built in `core/llama/`).

A model with a small context window gets a smaller set of tools.

## Tools

Each device registers the tools it can run and serves them to the other devices over MCP. The model calls `use_device` to run a tool on another device, and the tool runs there, with that device's permissions. A tool that needs an access the OS hasn't given yet asks the person on that device first.

The tools that act on a screen (tap, type, scroll, open an app and so on) keep one contract on every platform: they act on the target window, try the ways the OS offers in order, and return the settled screen as elements and a picture, so the model can check what happened.

## Pressing on another device

One device can press on another (`libxenon/control`). Presses are sent as one small JSON format, with positions as fractions of the target's screen. A device that can press on itself (Android, Mac, Windows, Linux) does so. An iPhone can't, so a paired device acts as its Bluetooth keyboard and mouse instead.

## Screens

The apps capture, encode (H.264) and draw the pixels. Go does the rest: who is watching, WebRTC, the network. Any number of devices can watch one screen.

## Voice

Wake word, speech-to-text and the owner's-voice check run on the device with sherpa-onnx. The natural voice runs on a second `llama-server`. A watch streams its mic to the device that answers chats, which hears, thinks, acts and speaks back.

## Plugins

A plugin is a small program xenon writes and keeps on one device: JavaScript that acts only through the tools it names, or a prompt the model answers each time. It is set off by a time, a notice, a place, the battery and more. See [plugins](plugins.md).

## Where to read more

Each folder of `libxenon` has its own README: [network](https://github.com/heyxenon/xenon-core/blob/main/libxenon/network/README.md), [chats](https://github.com/heyxenon/xenon-core/blob/main/libxenon/chats/README.md), [thinking](https://github.com/heyxenon/xenon-core/blob/main/libxenon/thinking/README.md), [tools](https://github.com/heyxenon/xenon-core/blob/main/libxenon/tools/README.md), [control](https://github.com/heyxenon/xenon-core/blob/main/libxenon/control/README.md), [screen](https://github.com/heyxenon/xenon-core/blob/main/libxenon/screen/README.md), [voice](https://github.com/heyxenon/xenon-core/blob/main/libxenon/voice/README.md), [plugins](https://github.com/heyxenon/xenon-core/blob/main/libxenon/plugins/README.md).
