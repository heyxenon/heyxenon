<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="common/logo/mark.svg">
  <img src="docs/media/mark-light.svg" width="112" alt="xenon">
</picture>

# xenon

**One assistant across your phone, watch, TV and computers.**<br>
It does what you ask on your devices, the way you would.

[![checks](https://github.com/heyxenon/heyxenon/actions/workflows/checks.yml/badge.svg)](https://github.com/heyxenon/heyxenon/actions/workflows/checks.yml)
[![licence: AGPL-3.0](https://img.shields.io/badge/licence-AGPL--3.0-3366e6)](LICENSE)
![Android · Wear OS · iPhone · Apple Watch · Mac · Linux · Windows](https://img.shields.io/badge/runs_on-Android_·_Wear_OS_·_iPhone_·_Apple_Watch_·_Mac_·_Linux_·_Windows-24272f)

[Website](https://heyxenon.com) · [Join the beta](https://heyxenon.com/download/) · [Install](docs/install.md) · [Build](docs/build.md)

<br>

<img src="docs/media/devices.png" width="900" alt="xenon on a Windows laptop, an Android phone and a Wear OS watch">

</div>

<br>

Most assistants live inside one device. xenon lives in all of them. Every device you own joins one private network, and from any of them you can ask xenon to act on any other: open an app, tap and type, read a notification, send a file, show a screen. It answers on the device you are holding, and works on the device you name.

## One ask, many devices

You are on the couch and your phone is somewhere else in the house. You ask your watch to play a song on the TV, and it plays. Then you ask it to show your laptop's screen, and the laptop's screen appears on the TV too.

<div align="center">

<img src="docs/media/watch-to-tv.gif" width="720" alt="A watch asks xenon to play a song on the TV, then to show a laptop's screen on it">

<sub><a href="docs/media/watch-to-tv.mp4">Watch the full clip</a></sub>

</div>

Some things only make sense with more than one device:

- **Hands covered in flour?** Tell your watch to set a timer, and your phone keeps time.
- **On the couch?** Ask your phone to open Notepad on your laptop and write the shopping list.
- **Leaving the house?** Ask your watch to lock the laptop you left on the desk.
- **Lost your phone?** Ask any device to ring it.
- **Need a file?** Ask for the photo on your phone and it arrives on your laptop.

## It uses your apps, the way you would

xenon doesn't need an integration for every app. It looks at the screen, taps, types and scrolls, so it works with the apps you already have.

<table>
  <tr>
    <td align="center" width="33%"><img src="docs/media/calculator.gif" width="240" alt="xenon opens the calculator and works out 128 times 3"></td>
    <td align="center" width="33%"><img src="docs/media/timer.gif" width="240" alt="xenon sets a two-minute timer"></td>
    <td align="center" width="33%"><img src="docs/media/plugin.gif" width="240" alt="xenon writes a plugin that reminds you to charge when the battery is low"></td>
  </tr>
  <tr>
    <td align="center"><b>Drives any app</b><br><sub>"Open the calculator and work out 128 times 3"</sub></td>
    <td align="center"><b>Does the everyday things</b><br><sub>"Set a timer for 2 minutes"</sub></td>
    <td align="center"><b>Keeps working when you're gone</b><br><sub>"When my battery drops below 20%, remind me to charge"</sub></td>
  </tr>
</table>

On Windows, the same way (sped up):

<table>
  <tr>
    <td align="center" width="50%"><img src="docs/media/windows-pancakes.gif" width="400" alt="xenon finds a pancake recipe and saves it in a new Notepad file on Windows"></td>
    <td align="center" width="50%"><img src="docs/media/windows-notepad.gif" width="400" alt="xenon opens Notepad, writes a shopping list and saves it on Windows"></td>
  </tr>
  <tr>
    <td align="center"><b>Does the whole job</b><br><sub>"Find a pancake recipe on the web, and write the ingredients and steps into a new Notepad file called pancakes"</sub></td>
    <td align="center"><b>Opens, types, saves</b><br><sub>"Open Notepad, write a shopping list with milk, bread and eggs, and save it as shopping"</sub></td>
  </tr>
</table>

## What's inside

| | |
|---|---|
| 🖐️ **Hands on every device** | Opens apps, taps, types and reads the screen on Android, Mac, Linux and Windows. A Mac can even type on an iPhone as its Bluetooth keyboard. |
| 🔔 **Notifications** | Reads and answers notifications, on the device they arrive on or from another one. |
| 🧩 **Plugins** | Describe a habit in plain words and xenon writes a small program for it, set off by a time, a notification, a place, the battery and more. It runs on its own, even when the app is closed. |
| 🎙️ **Voice** | Talk to it on any device, the watch included. |
| 🖥️ **Screens** | Watch or control another device's screen, or put one device's screen on another. |
| 📁 **Files** | List what's on a device and send it to another. |
| 🧠 **Your choice of model** | Use an API key, sign in with a subscription you already pay for, or run a model on your own device. |
| 🔒 **Private by design** | Your devices talk to each other over their own encrypted network, and nothing outside it can reach them. You can run that network yourself. |

## How it works

```mermaid
flowchart LR
    W["⌚ Watch"] --- N(("your private<br/>network"))
    P["📱 Phone"] --- N
    L["💻 Laptop"] --- N
    T["📺 TV"] --- N
    N --- M["🧠 Model<br/><sub>cloud or on device</sub>"]
```

- **One network per person.** Each device runs a [Tailscale](https://tailscale.com) node inside the app, joined to a [Headscale](https://github.com/juanfont/headscale) server. Devices sign in through the browser, or by a six-digit code on devices with no browser, such as a watch.
- **One library, every app.** The network, the chats, the tools and the model calls live in one Go library, [`shared/libxenon`](shared/libxenon/README.md). Each app is native and bundles it; the apps draw the screens and do what only their OS allows.
- **Chats follow you.** Every chat is shared by all your devices, and you choose which device answers.

## Get it

xenon is in a private beta. Ask for an invite at **[heyxenon.com/download](https://heyxenon.com/download/)** for builds for Android, Mac, Linux and Windows, and iPhone on request.

- [Install it and join your devices](docs/install.md)
- [Build it from source](docs/build.md)

## The code

| Folder | What it is |
|---|---|
| [`android/`](android/README.md) | Android phone, TV and Wear OS apps, in Kotlin and Compose |
| [`apple/`](apple/README.md) | Mac, iPhone and Apple Watch apps, in Swift and SwiftUI |
| [`desktop/`](desktop/README.md) | Linux and Windows app, in C# and Avalonia |
| [`shared/libxenon/`](shared/libxenon/README.md) | the Go library every app uses |
| [`shared/llama/`](shared/llama/README.md) | the `llama-server` build for models on your device |
| [`common/`](common/README.md) | what every app shares: words, icons, look, logo and font |

The look, icons, words, logo and font are generated from `common/` during the build. The generated files are gitignored, so edit `common/` instead.

## Contributing

Pull requests are welcome. Start with [CONTRIBUTING.md](CONTRIBUTING.md). To report a vulnerability, see [SECURITY.md](SECURITY.md). Everyone here follows the [code of conduct](CODE_OF_CONDUCT.md).

## Licence

xenon is free software under the [GNU Affero General Public License v3.0](LICENSE). The software it builds on, and their licences, are in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
