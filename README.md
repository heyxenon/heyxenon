<!-- v0.1.0 is a prerelease, so /releases/latest/ 404s; switch the links to /releases/latest/ after the first full release. -->
<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/header-dark.svg">
  <img src="docs/media/header-light.svg" width="720" alt="xenon: one assistant across your phone, watch, TV and computers">
</picture>

**Ask any of your devices to do something on any other.**<br>
xenon opens apps, taps, types and reads the screen on your phone, computer, TV and watch, over a private network of your own.

[![licence: AGPL-3.0](https://img.shields.io/badge/licence-AGPL--3.0-3366e6)](LICENSE)
[![openssf scorecard](https://img.shields.io/ossf-scorecard/github.com/heyxenon/heyxenon)](https://scorecard.dev/viewer/?uri=github.com/heyxenon/heyxenon)
[![openssf best practices](https://www.bestpractices.dev/projects/18390/badge)](https://www.bestpractices.dev/projects/18390)

[Download](https://heyxenon.com/download/) · [Website](https://heyxenon.com) · [Docs](docs/architecture.md) · [Contributing](CONTRIBUTING.md)

<br>

<img src="docs/media/calculator.gif" width="300" alt="xenon opens the calculator on an Android phone and works out 128 times 37">
<br><sub><a href="docs/media/calculator.mp4">Watch as video</a></sub>

<br>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/platforms-dark.svg">
  <img src="docs/media/platforms-light.svg" width="760" alt="Android, Fire TV, Wear OS, Windows, Mac, Linux, iPhone, Apple Watch">
</picture>

</div>

## What it does

You say or type an ask on one device. xenon does the work on the device you name, with the apps that are already there, and answers on the device in your hand.

- "Open Notepad on my laptop and write the shopping list."
- "Set a timer for 2 minutes." (said to the watch)
- "Lock my laptop."
- "Ring my phone."
- "Send the last photo from my phone to my laptop."
- "When my battery drops below 20%, remind me to charge."

You choose the model: an API key, a subscription you already have (such as a ChatGPT plan), or a model that runs on your own device.

## See it

<table>
  <tr>
    <td align="center" width="50%"><a href="docs/media/timer.mp4"><img src="docs/media/timer.gif" width="260" alt="xenon sets a two-minute timer"></a><br><sub>"Set a timer for 2 minutes"</sub></td>
    <td align="center" width="50%"><a href="docs/media/plugin.mp4"><img src="docs/media/plugin.gif" width="260" alt="xenon writes a plugin that reminds you to charge when the battery is low"></a><br><sub>"When my battery drops below 20%, remind me to charge"</sub></td>
  </tr>
</table>

<div align="center">

<a href="docs/media/windows-pancakes.mp4"><img src="docs/media/windows-pancakes.gif" width="640" alt="xenon finds a pancake recipe on the web and saves it in a new Notepad file on Windows"></a>

<sub>On Windows (sped up): "Find a pancake recipe on the web, and write the ingredients and steps into a new Notepad file"</sub>

</div>

## Download

xenon is free. There is no store listing yet.

| Platform | Store | Direct download | Build from source |
|---|---|---|---|
| Android phone | not yet | [xenon.apk](https://github.com/heyxenon/xenon-android/releases/download/v0.1.0/xenon.apk) | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| Fire TV, Android TV | not yet | [xenon-tv.apk](https://github.com/heyxenon/xenon-android/releases/download/v0.1.0/xenon-tv.apk) | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| Wear OS | not yet | [xenon-watch.apk](https://github.com/heyxenon/xenon-android/releases/download/v0.1.0/xenon-watch.apk) | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| Windows | not yet | [xenon-setup.exe](https://github.com/heyxenon/xenon-desktop/releases/download/v0.1.0/xenon-setup.exe) | [xenon-desktop](https://github.com/heyxenon/xenon-desktop#build) |
| Mac | not yet | [xenon-mac.dmg](https://github.com/heyxenon/xenon-apple/releases/download/v0.1.0/xenon-mac.dmg) | [xenon-apple](https://github.com/heyxenon/xenon-apple#build) |
| Linux | not yet | [.deb x86_64](https://github.com/heyxenon/xenon-desktop/releases/download/v0.1.0/xenon-linux-x86_64.deb) · [.deb arm64](https://github.com/heyxenon/xenon-desktop/releases/download/v0.1.0/xenon-linux-arm64.deb) | [xenon-desktop](https://github.com/heyxenon/xenon-desktop#build) |
| iPhone | not yet | not yet | [xenon-apple](https://github.com/heyxenon/xenon-apple#build) |
| Apple Watch | not yet | not yet | [xenon-apple](https://github.com/heyxenon/xenon-apple#build) |

Or pick your devices at **[heyxenon.com/download](https://heyxenon.com/download/)**. Every release is on its repository's releases page: [Android](https://github.com/heyxenon/xenon-android/releases), [Apple](https://github.com/heyxenon/xenon-apple/releases), [Windows and Linux](https://github.com/heyxenon/xenon-desktop/releases). Android outside a store, Windows, Linux and Mac update themselves from a signed list.

Install it on two devices, sign in on each, and they find each other. A watch or TV joins with a six-digit code that you type on a device already in your network.

## What works where

✓ works today · β built, not yet checked on the current build · ○ planned · blank: not possible or not planned

| | Android | Fire TV | Wear OS | Windows | Mac | Linux | iPhone | Apple Watch |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Chat | ✓ | | | ✓ | ✓ | ✓ | ✓ | |
| Voice on the device ("Hey xenon") | ✓ | | | ✓ | ✓ | ✓ | ✓ | |
| Ask by voice through another device | ✓ | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Use apps: open, read the screen, tap, type | ✓ | β | open apps | ✓ | ✓ | ✓ | by keyboard¹ | |
| Act as a Bluetooth keyboard for an iPhone | ✓ | | | ○ | ✓ | ✓ | | |
| Read and answer notifications | ✓ | | | | | | | |
| Plugins (habits that run on their own) | ✓ | β | | ✓ | ✓ | ✓ | ✓ | |
| Share and control screens | ✓ | β | | ✓ | ✓ | ✓ | broadcast | |
| Send files | ✓ | β | | ✓ | ✓ | ✓ | ✓ | |
| Skills (remembered ways of doing a task) | ✓ | β | | ✓ | ✓ | ✓ | ✓ | |
| Timers and alarms | ✓ | | ✓ | | | | | |
| Reminders and calendar | ✓ | | | | | | ✓ | |
| Lock the screen | ✓ | | | ✓ | ✓ | ✓ | | |
| Ring when lost | ✓ | | | | | | | |
| Shell commands and windows | | | | ✓ | ✓ | ✓ | | |
| Shortcuts | | | | | ✓ | | ✓ | |
| Heart rate and steps | | | ✓ | | | | | |
| Model on the device | ✓ | | | ✓ | ✓ | ✓ | ○ | |

¹ iOS lets no app control other apps. A Mac, Android phone or Linux computer paired with the iPhone as a Bluetooth keyboard does it instead. A locked iPhone can't be reached, and xenon never types a passcode.

What's next is in the [roadmap](docs/ROADMAP.md).

## How it works

1. Every device you own runs xenon and joins one private, encrypted network (Tailscale, with a Headscale server).
2. One device answers the chats: it runs the model, in the cloud or on the device itself.
3. The model picks tools. A tool for another device runs on that device, with that device's permissions.
4. Screen tools return what they did and the screen after it, so the model can check its work.

More in [architecture](docs/architecture.md).

## The code

| Repository | What it is |
|---|---|
| [xenon-core](https://github.com/heyxenon/xenon-core) | the Go library every app runs: network, chats, tools, plugins, voice, model calls |
| [xenon-android](https://github.com/heyxenon/xenon-android) | Android phone, Fire TV and Android TV, Wear OS, in Kotlin |
| [xenon-apple](https://github.com/heyxenon/xenon-apple) | Mac, iPhone and Apple Watch, in Swift |
| [xenon-desktop](https://github.com/heyxenon/xenon-desktop) | Windows and Linux, in C# and Avalonia |

This repository holds the overview and the docs. Each app repository has xenon-core as a submodule at `core/`.

## Docs and help

- [Architecture](docs/architecture.md): how the core, the apps and the network fit together
- [Plugins](docs/plugins.md): what they can be set off by on each device, and their limits
- [Roadmap](docs/ROADMAP.md)
- [Support](docs/SUPPORT.md): where to ask, and how to report a bug
- [Contributing](CONTRIBUTING.md) · [Security](https://github.com/heyxenon/.github/blob/main/SECURITY.md) · [Code of conduct](CODE_OF_CONDUCT.md)

## Licence

xenon is free software under the [GNU Affero General Public License v3.0](LICENSE). Every part of it is open. The software it builds on, and their licences, are in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
