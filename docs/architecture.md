# Architecture

This page is about how xenon works inside. For what works on which device, and why some devices do less, see [what works where](platforms.md).

It starts with the big picture and gets more technical as it goes. The last two sections, [numbers worth knowing](#numbers-worth-knowing) and [where the code is](#where-the-code-is), are mostly for developers.

- [The parts](#the-parts)
- [A request, from one device to another](#a-request-from-one-device-to-another)
- [Inside one device](#inside-one-device)
- [Your network](#your-network)
- [Joining a device](#joining-a-device)
- [Tools](#tools)
- [Chats on every device](#chats-on-every-device)
- [The model](#the-model)
- [Voice](#voice)
- [Screens and control](#screens-and-control)
- [Reaching an iPhone](#reaching-an-iphone)
- [Plugins](#plugins)
- [Store builds (coming)](#store-builds-coming)
- [Updates and releases](#updates-and-releases)
- [Secrets, usage counts and the app's text](#secrets-usage-counts-and-the-apps-text)
- [Numbers worth knowing](#numbers-worth-knowing)
- [Where the code is](#where-the-code-is)

## The parts

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="media/modules-dark.svg">
  <img alt="How xenon is built. Each device runs an app made for its OS (Kotlin on Android, TV and Wear OS; Swift on iPhone and Mac; C# on Windows and Linux) with xenon-core inside. On the Mac it is opened up: xenon-core holds network, chats, thinking, tools, control, screen, plugins, files and voice, and meets the app through bind. The devices talk to each other directly, encrypted. xenon's server signs you in, keeps the device list, gives join codes, and passes traffic on, still encrypted, only when two devices can't connect directly. The Apple Watch runs Swift with a small Rust core of its own, has no xenon-core, and always goes through the server. Only the answering device talks to your model: an API key, a ChatGPT plan, your own model server, a model on the device, or, from the next release, a model lent by another device." src="media/modules-light.svg" width="100%">
</picture>
<p align="center"><sub>How xenon is built: every device but the Apple Watch runs xenon-core inside an app made for its system. The devices talk to each other directly where they can, xenon's server helps them meet, and only the answering device talks to your model.</sub></p>

Your devices talk to each other directly wherever they can. xenon's server signs you in, keeps the list of your devices, and helps them find each other. It carries their traffic only when they can't connect directly.

```mermaid
flowchart LR
  subgraph net["Your network"]
    phone["Phone (answering device)"]
    laptop["Laptop"]
    tv["TV"]
  end
  phone <-->|"directly, encrypted"| laptop
  phone <--> tv
  laptop <--> tv
  server["xenon's server"] -.-|"introduces them, relays if direct fails"| net
  applewatch["Apple Watch"] <-->|"always through the server"| server
  phone -->|"what you asked"| ai["Your model"]
```

- **An app on each device**, made for its OS: Kotlin on Android, Swift on Apple, C# on Windows and Linux.
- **xenon-core inside each app**, except the Apple Watch's ([why](#inside-one-device)). It's one shared library that holds everything not tied to the OS: the network, chats, tools, plugins, voice, screens and the model calls. Because it's written once, those behave the same in every app.
- **Your network.** Your devices, joined after you sign in. Every device, a Wear OS watch included, is a full member and talks to the others directly where it can, encrypted.
- **xenon's server.** It signs you in, tells each device where to find the others, hands out join codes and removes devices. When two devices can't reach each other directly, and always for the Apple Watch, it passes their traffic on, still encrypted. It decides which devices are in your network and hands out their keys, as in any Tailscale-style network, so you trust it not to slip in a device of its own. It can't read what they send. You can run your own xenon server ([how](#where-the-code-is)).
- **Your model**: an AI provider, your own model server, or a model on one of your devices. From the next release, a device can also use a model running on another of your devices. Only the answering device talks to it. xenon has no online AI service of its own.

## A request, from one device to another

You ask on one device, the answering device decides what to do, and the device you named does the work.

```mermaid
sequenceDiagram
  actor you as You
  participant watch as Watch
  participant phone as Phone (answering device)
  participant ai as Your model
  participant laptop as Laptop
  you->>watch: "Write the list in Notepad on my laptop"
  watch->>phone: your voice
  phone->>ai: what you asked, and the tools it can use
  ai-->>phone: open Notepad on the laptop
  phone->>laptop: open Notepad, type the list
  laptop-->>phone: done, and how the screen looks now
  phone-->>watch: "Done", spoken
```

- The **answering device** is the one whose model answers a chat. Each device chooses: its own model, or "another device answers". A watch always sends what you say to another device. A Wear OS watch reaches the phone over your network like any device; an Apple Watch goes through xenon's server on the way, still encrypted.
- A **tool** is one action on a device, such as open an app or tap. The model sees the answering device's own tools. When it needs another device's tools, it finds them through one tool that lists and runs them.
- The tool runs on the laptop, with the laptop's own permissions. The phone never reaches into the laptop's apps itself.
- A tool reports what it did. If it acted on a screen, it also sends back how the screen looks now, so the model can check its work.

## Inside one device

The app does what only the OS allows. xenon-core does the rest.

| The app does | xenon-core does |
|---|---|
| draws xenon's screens | your network and the links to your other devices |
| reads and taps the screen | chats |
| Bluetooth | the model calls |
| notifications | tools and plugins |
| screen capture | voice, screens over the network, updates |

They meet in two places. The app calls xenon-core mostly through one function, `Call`, plus a few to start and stop it and to pass in sound and screen frames. xenon-core calls the app back when it needs the OS: to update what the app shows, use Bluetooth, tap and press keys, show frames of another device's screen, open a web page, speak, or read and write secrets. The code for both is in [xenon-core](https://github.com/heyxenon/xenon-core#how-it-works).

How each app holds xenon-core:

| App | How xenon-core is inside |
|---|---|
| Android, iPhone, Mac | built into the app as a library |
| Windows | loaded by the app as a library |
| Linux | a small separate program that runs beside the app ([why](https://github.com/heyxenon/xenon-core#where-it-runs)) |
| Apple Watch | not at all. xenon-core can't run on watchOS, so the watch has its own smaller core, written in Rust. It reads the same settings and sends all its traffic through xenon's server |

## Your network

Every device is a full member of your network on its own; the Apple Watch reaches it through xenon's server.

- Devices talk to each other directly, encrypted. When no direct path works, xenon's server passes the encrypted traffic on.
- Only your own devices can call in to a device.
- Each pair of devices keeps one **link** open between them. As soon as it opens, each device tells the other its name, kind and model, what it can do, and which permissions are missing, and it sends an update whenever any of that changes.
- The link also carries **changes** as they happen: chat changes, a reply as it's being written, voice, and plugin changes.

## Joining a device

A device without a browser shows a code, and you type it on a device that's already in your network.

```mermaid
sequenceDiagram
  participant tv as New TV
  participant server as xenon's server
  actor you as You
  participant phone as Your phone
  tv->>server: ask for a join code
  server-->>tv: join code
  tv->>you: shows the code
  you->>phone: type the code
  phone->>server: add this device
  server-->>tv: you're in
```

- A device with a browser joins when you **sign in** instead.
- A code works once, and for 10 minutes.
- A device's identity (its ID, and the secret that proves it's yours) lives in the OS's secret store. Where that store outlives the app, a reinstalled app joins again as the same device. On Android, a copy is kept in Google's Block Store, which needs Google backup on; elsewhere it isn't confirmed yet ([table](platforms.md#joining)).
- **Remove a device** takes another device out of your network. To come back, it has to join again from scratch: by signing in, or with a new join code. The request goes through xenon's server, because only the server can remove a device.
- **Leave** takes this device out. Its chats are first copied to one of your devices that's online.
- **Delete your account** removes your whole network and your sign-in. It's coming.

## Tools

Each device offers its own tools to your other devices.

- One list in xenon-core, the catalogue, names every tool once, along with the kinds of device it runs on.
- A device offers a tool only if the catalogue lists its kind **and** xenon-core or the app can actually do it.
- To read a screen, a tool returns a picture of it plus a list of its buttons and fields and their text. On Fire TV it's the picture only.
- Only one tool acts on a screen at a time, whoever asks: this device's model, another device's, or a plugin.
- When a tool needs a permission that's missing, it says so. The device shows "Needs your OK" and runs the tool once you allow it.
- Models that can only read a little at a time get fewer tools, so there's room left for the conversation. xenon sorts its tools into three sets for this: essential, standard and extended ([sizes](#numbers-worth-knowing)).
- Your devices can use each other's tools, including running commands on a computer. xenon checks with you first only for a few things ([which](platforms.md#ask-here-act-there)).

## Chats on every device

A chat follows you: it moves to the device you're typing on, if that device has its own model and the chat isn't busy somewhere else.

```mermaid
flowchart TD
  send["You send a message"] --> reach{"Last device replies within 10 s?"}
  reach -->|"yes"| busy{"Is it busy answering?"}
  busy -->|"yes"| there["It keeps the chat"]
  busy -->|"no"| own{"Your device has its own model?"}
  own -->|"yes"| here["Your device takes the chat"]
  own -->|"no"| there
  reach -->|"no"| own2{"Your device has its own model?"}
  own2 -->|"yes"| here
  own2 -->|"no"| offline["The chat shows offline"]
```

- Your phones, tablets and computers keep a copy of every chat. A TV and a Wear OS watch keep one without showing it. The Apple Watch keeps none.
- If two devices add to the same chat while they can't reach each other, xenon keeps both: one side becomes a new chat with the device's name after its title, the same on every device.
- Deleting a chat deletes it on every device.

## The model

The answering device talks to the model itself, with no xenon server in between.

- It sends what you asked, runs the tools the model picks, and sends back what happened, over and over until the model has its answer. That's why one answer can take many model calls; xenon stops at 500. If you pay your provider per use, a long task costs more.
- It calls an AI provider with your API key or ChatGPT plan, your own model server (Ollama, LM Studio, or any server that speaks OpenAI's or Anthropic's API), or a model on the device.
- A model on the device is one of five open Qwen models. You download it once, and it runs on the device through `llama-server`, a small model server bundled with the app: inside the app on an iPhone, and as a helper program beside the app elsewhere. That's the only model server xenon has, and it lives on your device.
- Long chats get shortened as they grow, so they still fit what the model can read at once.

## Voice

xenon turns your voice into text on the device.

- On the device, xenon notices when you start speaking, turns your speech into text, listens for "Hey xenon", and, if you turned on **Answer only my voice**, checks that it's you.
- The speech files download once. Each is checked against a known checksum (a short code worked out from the file), so a file that's been changed is refused.
- On Windows and Linux, xenon-core opens the microphone itself; elsewhere the app passes the sound in.
- When you **talk through another device**, your voice goes to the answering device, which turns it into text, answers and speaks. Its voice comes back to you. If you taught xenon your voice, a voice print goes along, so the answering device knows it's you. A voice print is a set of numbers that describe how you sound, not a recording. All of this stays inside your network. A watch talks only this way.

## Screens and control

A screen travels as live video, straight from one device to another.

- To **show this screen**, the app captures the screen and compresses it as video. xenon-core sends it over your network to the device that wants to **see a screen**, and that device's app plays it.
- To **take control**, the viewer sends taps, keys and drags back. Positions are sent as fractions of the screen, so it doesn't matter if the two screens are different sizes.

To tap and type on a device (call it the target), xenon tries, in order:

1. the target itself, if xenon can act on its own screen;
2. the device that asked, if it's the target's Bluetooth keyboard;
3. any other device of yours that's the target's Bluetooth keyboard and is online.

## Reaching an iPhone

An iPhone can't act on itself. So a nearby device of yours rings its doorbell, and the iPhone's Bluetooth keyboard opens xenon and taps for it.

```mermaid
sequenceDiagram
  participant mac as Mac (keyboard and doorbell)
  participant iphone as iPhone
  mac->>iphone: ring the doorbell, over Bluetooth
  iphone-->>mac: xenon wakes, back on your network
  mac->>iphone: Cmd+Space, "xenon", Enter
  mac->>iphone: tap Start Sharing
  iphone-->>mac: its screen, live
  mac->>iphone: taps and keys, over Bluetooth
```

- A **Bluetooth keyboard** is one of your devices acting as a Bluetooth keyboard and mouse for another. You pair it once in the iPhone's (or other device's) Bluetooth settings.
- The **doorbell** is a Bluetooth signal a nearby device of yours sends to wake xenon on a paused iPhone. xenon tries the devices likeliest to be close first, until one gets through: the device that asked, then the iPhone's Bluetooth keyboards, then your other devices. The one that rings doesn't have to be the keyboard. Each doorbell keeps a secret for each iPhone that listens to it, so a ring from anyone else is ignored.
- xenon skips what isn't needed: it rings only if xenon there doesn't answer, and opens xenon only if it isn't already in front. Without a Bluetooth keyboard among your devices, it can't bring the iPhone's screen up at all. When a paused iPhone is the answering device for a chat, only the ring and the opening happen.
- Nobody has tried the doorbell on a real device yet.
- Windows can ring the doorbell, but can't be the keyboard ([why](platforms.md#why-some-devices-can-do-less)).

## Plugins

A plugin does nothing until you turn it on. After that, each time its trigger fires, it runs within its limits.

- A plugin is either a **code plugin** (a short program, run by a JavaScript engine inside xenon-core) or a **thinking plugin** (a prompt the model answers each time it runs).
- Each plugin lives on one device and runs there. The Plugins page on a phone or computer lists the plugins of every device, and can turn on, run or remove any of them.
- A **trigger** starts it: a time, Run now, your reply, a **signal** from outside, one of your devices coming online or going offline, or something the OS reports, such as the battery, the screen locking, a place, Bluetooth or a notification.
- A plugin runs only if you've turned it on and **Pause all** is off. Pause all is one switch that every device follows; Run now still works while it's on.
- The limits on what a plugin may do, how long it runs and how often it asks the model are in [plugins](platforms.md#plugins). xenon checks a time trigger's spacing when the plugin is written.
- On an iPhone, a plugin runs only while xenon is open, or when a place trigger wakes it ([more](platforms.md#plugins)).

## Store builds (coming)

A store build works on your other devices, but never reads or taps its own screen.

```mermaid
flowchart LR
  store["Store build on a phone"] -->|"acts on"| laptop["Your laptop"]
  store -->|"acts on"| tv["Your TV"]
  store -.->|"never reads or taps"| self["Its own screen"]
```

The store builds come from the same code as the direct downloads, with one switch in xenon-core. What that changes, feature by feature, is in [store builds](platforms.md#store-builds-coming). Inside:

- The switch leaves out the tools that read or tap the device's own screen, and running a command or a Shortcut. Answering or dismissing a notification asks you first. A plugin turns on only on its own device, after you've seen its code or prompt, its triggers and its tools.
- A store build's own xenon never sees, taps on or controls its own screen: xenon-core refuses the presses and the watching, and the app leaves its own screen tools out. The Google Play build keeps one of them, "open an app", for any of your devices, while xenon is open on it.
- Your other devices get no tool from a store build that reads or taps its screen.
- Two xenon apps on one phone, such as the direct download and the Google Play build, find each other and agree that they're one device. That stops the store build from using the other app as a way round its rule. This hasn't been tried on a real phone yet.
- From the store builds on, every request between devices says which device it comes from. A device then refuses screen requests from another xenon app on the same device, or from an app that names no device. A store build also won't act on a device that names none.

## Updates and releases

A direct download takes an update only from a list it can check.

```mermaid
flowchart LR
  fetch["Fetch the version list"] --> signed{"Signed by xenon, and newer?"}
  signed -->|"no"| keep["Keep this version"]
  signed -->|"yes"| get["Download it"]
  get --> match{"Size and checksum match?"}
  match -->|"no"| keep
  match -->|"yes"| ready["Ready to install"]
```

- The app checks once a day. The list of versions carries xenon's signature, and the app refuses a list without it. It only takes a version newer than its own. Once the file is downloaded, its size and checksum must match the list, or the file is thrown away.
- On Android, Windows and Linux, it skips the check on mobile data or other connections you pay for by use (metered), unless you tap Check for updates.
- On Android, Windows and Linux, you press Restart to update, and the app installs it: through Android's installer, the Windows installer, or the .deb on Linux, which asks for your password. On Android 12 and later, once xenon has updated itself one time, later updates install by themselves while xenon isn't open. The Mac uses its own updater, which checks the same kind of signature and installs by itself.
- The store builds update from their store. A build from source updates when you build it again.
- Each release is built on xenon's own machines. Then a GitHub workflow signs every file, so anyone can check where it came from.

## Secrets, usage counts and the app's text

- **Secrets** (API keys, the ChatGPT sign-in, the device's identity, doorbell secrets) live in the OS's secret store. On Linux without one, they go to a file.
- **Usage counts** are off until you turn them on, and a build from source sends none. They count things like "opened", "model chosen" and "device joined". What each one carries is in [updates and privacy](platforms.md#updates-and-privacy).
- **The app's text, icons and look** come from one place in xenon-core, so every app says the same thing the same way. Each app's build writes them into the app.

## Numbers worth knowing

A model reads text in **tokens**, small pieces of words. How many it can hold at once, its context window, decides which tool sets it gets.

| What | Value |
|---|---|
| Join code | six digits, or eight from the next release; works once, lasts 10 minutes |
| Chat takeover | the last device has 10 seconds to reply before yours takes over |
| A question xenon asks you, such as "Needs your OK" | waits 2 minutes for your answer |
| "Not now" on "Needs your OK" | 30 minutes |
| Devices talk on | port 8790, inside your network |
| Link between two devices | one per pair; a check every 5 seconds; messages up to 1 MB |
| Sending files | 2 MB pieces, up to 512 MB |
| Model calls in one answer | at most 500 |
| Chat shortening | at 20,000 tokens, or 60% of the model's context window |
| Tool sets | up to 8,192 tokens: essential; up to 32,768: also standard; more: also extended |
| Run a command | stops after 2 minutes |
| iPhone "may be locked" | 15 seconds after the keyboard tried |
| Bluetooth keyboard lets go | 2 minutes after the last key or tap |
| Talking through another device | about 85 KB a second up, 128 KB a second back |
| Updates | once a day; Android, Windows and Linux skip metered connections |

## Where the code is

From here on, the names are the real ones in the code.

| Part | Built with | Where |
|---|---|---|
| Between app and xenon-core | gomobile on Android and Apple; a C library on Windows; `xenon-stdio` on Linux | [`libxenon/bind`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/bind), [`libxenon/cmd`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/cmd) |
| Your network, links, device state | Tailscale's tsnet inside each app; WireGuard; a WebSocket per link for changes; HTTP for requests, such as running a tool; log upload to Tailscale off | [`libxenon/network`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/network) |
| xenon's server: sign-in, telling devices where to find each other, relaying | Headscale, with its sign-in provider and its built-in relay (DERP), at `heyxenon.store`. That's the server; `heyxenon.com` is the website and hosts the update list | outside these repositories |
| xenon's server: join codes, removing devices, deleting an account (coming) | `xenon-join` | [`libxenon/cmd/xenon-join`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/cmd/xenon-join) |
| xenon's server: the Apple Watch's way in | `xenon-relay`, over HTTPS; it carries the watch's encrypted stream as bytes it can't read | [`libxenon/cmd/xenon-relay`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/cmd/xenon-relay) |
| Chats | SQLite on every device | [`libxenon/chats`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/chats) |
| The model | Google's Agent Development Kit; providers; `llama-server` for a model on this device | [`libxenon/thinking`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/thinking), [`libxenon/providers`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/providers) |
| Tools, ask here and act there | an MCP tool server on each device (MCP is a standard way to offer tools to a model); the catalogue; `use_device` | [`libxenon/tools`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/tools) |
| Control and the Bluetooth keyboard | Bluetooth HID, the standard keyboard-and-mouse profile (classic Bluetooth on Android and the Mac; Bluetooth Low Energy on Windows and Linux) | [`libxenon/control`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/control) |
| Screens | H.264 from the app; WebRTC (pion) in xenon-core | [`libxenon/screen`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/screen) |
| Voice | Silero VAD, Moonshine speech to text, a "Hey xenon" detector, a voice check; files from Hugging Face, pinned by sha256 | [`libxenon/voice`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/voice) |
| Plugins | a JavaScript engine (goja) for code plugins | [`libxenon/plugins`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/plugins) |
| Updates | `latest.json` signed with ed25519; Sparkle on the Mac; Velopack on Windows; Sigstore for release files | [`libxenon/internal/update`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/internal/update) |
| Usage counts | Google Analytics | [`libxenon/internal/usage`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/internal/usage) |
| Settings the apps ship with | servers, models, limits | [`libxenon/xenon.jsonc`](https://github.com/heyxenon/xenon-core/blob/main/libxenon/xenon.jsonc) |
| The app's text, icons and look | one source, written into each app at build | [`xenon-core/common`](https://github.com/heyxenon/xenon-core/tree/main/common) |
| Android phone, TV, Wear OS | Kotlin | [`xenon-android/android`](https://github.com/heyxenon/xenon-android/tree/main/android) |
| Mac, iPhone, Apple Watch | Swift; the watch's core in Rust (tailscale-rs, UniFFI) | [`xenon-apple/apple`](https://github.com/heyxenon/xenon-apple/tree/main/apple) |
| Windows and Linux | C# and Avalonia | [`xenon-desktop/desktop`](https://github.com/heyxenon/xenon-desktop/tree/main/desktop) |

To run your own xenon server, run Headscale with `xenon-join` and `xenon-relay`, and change the addresses in `xenon.jsonc` before you build the apps. Deleting an account (coming) also needs access to the sign-in provider that Headscale uses.
