<div align="center">

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/header-dark.svg">
  <img src="docs/media/header-light.svg" width="720" alt="xenon: one assistant across your phone, watch, TV and computers">
</picture>

**Ask on one of your devices. xenon does it on another.**<br>
An assistant for your own phones, watches, TVs and computers, joined into one private network.

[![licence: AGPL-3.0](https://img.shields.io/badge/licence-AGPL--3.0-3366e6)](LICENSE)
[![openssf scorecard](https://img.shields.io/ossf-scorecard/github.com/heyxenon/heyxenon)](https://scorecard.dev/viewer/?uri=github.com/heyxenon/heyxenon)
[![openssf best practices](https://www.bestpractices.dev/projects/18390/badge)](https://www.bestpractices.dev/projects/18390)

[Download](https://heyxenon.com/download/) · [What works where](docs/platforms.md) · [Architecture](docs/architecture.md) · [Contributing](CONTRIBUTING.md)

<br>

<img src="docs/media/calculator.gif" width="300" alt="xenon opens the calculator on an Android phone and works out 128 times 37">
<br><sub><a href="docs/media/calculator.mp4">Watch as video</a></sub>

<br>

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/platforms-dark.svg">
  <img src="docs/media/platforms-light.svg" width="760" alt="Android, Fire TV, Wear OS, Windows, Mac, Linux, iPhone, Apple Watch">
</picture>

</div>

## What xenon is

xenon is an assistant that lives on your own devices. You type or talk to it on one device, and it does the job on whichever device you name, with the apps already there. Then you get the answer back where you asked.

A few things you can say:

- "Open Notepad on my laptop and write the shopping list."
- "Open YouTube on the TV and play some lo-fi."
- "Lock my laptop."
- "Ring my phone."
- "On my iPhone, open Settings and search for Wi-Fi." (Your Mac types on the iPhone as its Bluetooth keyboard.)
- "When my battery drops below 20%, remind me to charge."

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

### What xenon is not

- **Not an AI service.** It has no model of its own; you bring one.
- **Not for other people's devices.** Every device in your network trusts the others fully, so add only devices you control.
- **Not a cloud app.** Chats stay on your devices, and xenon's server can't read what they send each other.

## What it can do

- **Join your devices.** Sign in on each device, and they join one network: **your network**. A watch or a TV has no browser, so it shows a short code instead, and you type that code on a device that's already in.
- **Ask and chat.** Type or talk on any device. Your phones, tablets and computers each keep a copy of every chat, so you can carry on anywhere.
- **Bring your own model.** The **model** is the AI that reads what you ask and decides what to do. xenon doesn't come with one, and has no AI service of its own. Use an API key, a ChatGPT plan, your own model server (such as Ollama or LM Studio), or a model you download onto the device.
- **Voice.** Press the mic, say "Hey xenon", or talk into a watch and let another device answer.
- **Ask here, act there.** xenon opens apps, reads the screen, taps and types on the device you name. Once it works out how to use an app, it saves a note about it, called a **skill**, and reads it next time.
- **Everyday jobs.** Timers, alarms, calendar, reminders, notifications, files, media, shell commands and more, wherever the device allows.
- **Screens and control.** Watch another device's screen live, and take control of it yourself with your mouse, keys or fingers.
- **Reach an iPhone.** iOS doesn't let any app act on other apps. So another device of yours, such as a Mac, becomes the iPhone's Bluetooth keyboard and taps for xenon.
- **Plugins.** Small automations xenon writes for you, such as a reminder when the battery runs low. Each one stays off until you turn it on.
- **Updates.** The direct downloads update themselves on most devices ([where](docs/platforms.md#updates-and-privacy)).

## Your network and your data

- **Only your devices.** Only devices in your network can reach each other, and they find each other wherever they're online, not only at home.
- **Your devices trust each other.** Any of your devices can use any other's tools, including running a shell command on a computer, and xenon doesn't stop to ask. It checks with you only before it removes a plugin, runs an Apple Shortcut, or adds to an iPhone's calendar or reminders ([more](docs/platforms.md#ask-here-act-there)). Your phone or computer may still show its own prompts. So add only devices you control, and if you lose one, remove it from another.
- **The model acts on what it reads.** xenon shows the model what's on a screen, then does what the model picks. A web page or a message could try to talk it into something, and there's no confirmation step for commands. Pick a model you trust. The one hard stop, on Android phones and computers: xenon won't tap on permission or password prompts; those stay with you. The one exception: when another of your devices asks to watch an Android phone's screen, xenon answers Android's question about sharing it.
- **xenon's server** signs you in, decides which devices are in your network, tells each device where to find the others, hands out join codes and removes devices. When two devices can't reach each other directly, and always for an Apple Watch, it passes their traffic on, still encrypted, so it can't read it. Like the server in any Tailscale-style network, it also hands out each device's keys, so you're trusting it not to slip in a device of its own. If you'd rather not leave that to anyone else, you can run your own xenon server and build the apps from source ([how](docs/architecture.md#where-the-code-is)).
- **Your data.** Chats stay on your devices, and your voice turns into text on your own devices. What you ask, and whatever xenon reads to do the job (such as a screen, your calendar, contacts, files or location), goes to the AI provider you chose, unless the model runs on your own device or model server. **Usage counts** go to Google Analytics, but only if you turn them on, and they never include chat text, files or names.

## Download

| Device | Direct download | Store build (coming) | Build from source |
|---|---|---|---|
| Android phone or tablet | [releases](https://github.com/heyxenon/xenon-android/releases) | Google Play | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| TV: Android TV, Google TV, Fire TV | [releases](https://github.com/heyxenon/xenon-android/releases) | Google Play, not for Fire TV | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| Wear OS watch | [releases](https://github.com/heyxenon/xenon-android/releases) | Google Play | [xenon-android](https://github.com/heyxenon/xenon-android#build) |
| iPhone, iPad, Apple Watch | none yet | App Store | [xenon-apple](https://github.com/heyxenon/xenon-apple#build) |
| Mac | [releases](https://github.com/heyxenon/xenon-apple/releases) | App Store (with the iPhone app) | [xenon-apple](https://github.com/heyxenon/xenon-apple#build) |
| Windows, Linux | [releases](https://github.com/heyxenon/xenon-desktop/releases) | none | [xenon-desktop](https://github.com/heyxenon/xenon-desktop#build) |

Or pick your devices at **[heyxenon.com/download](https://heyxenon.com/download/)**.

**Releases.** Each repository with code has its own releases page: [xenon-android](https://github.com/heyxenon/xenon-android/releases), [xenon-apple](https://github.com/heyxenon/xenon-apple/releases), [xenon-desktop](https://github.com/heyxenon/xenon-desktop/releases) and [xenon-core](https://github.com/heyxenon/xenon-core/releases). Every file on a release page has a `.sigstore.json` signature beside it ([how to check it](docs/RELEASING.md#verify-a-download)).

There's no iPhone download yet. To use xenon on an iPhone today, you build from source with Xcode and your own Apple developer team ([how](https://github.com/heyxenon/xenon-apple#build)).

The Google Play and App Store versions, the **store builds**, are coming. The main difference: a store build doesn't read or tap the screen of the device it's installed on. Except on the Mac, you can still show that screen to your other devices, and the store build still works on them as usual ([what else changes](docs/platforms.md#store-builds-coming)).

## What works where

The short version: Android phones and computers do the most. A TV is mostly something your other devices work on. A watch is for talking. An iPhone needs a hand from another device.

The table is for the direct download, and on iPhone and Apple Watch, for the build from source. We haven't tried an iPad, the Apple Watch app or the doorbell on a real device yet, and Wear OS watches haven't been tried on the current version yet.

✓ works · S needs a setup or permission from you first · F only while xenon is open · B needs another device of yours · ✗ the OS doesn't allow it · — not built yet (not an OS limit) · ? not confirmed yet

| | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Your other devices can act on it | ✓ | ✓ | ✓ | ✓ | ✗¹ | ✓ | ✓ | ✓ |
| Type to ask | ✓ | — | — | ✓ | ?¹ | ✓ | ✓ | ✓ |
| Talk | S² | — | B | S | ?¹ | S³ | S⁴ | S⁵ |
| Model on this device | ✓² | — | — | ✓⁸ | — | ✓³ | ✓ | ✓ |
| Use apps | S | S | — | B | ✗ | S | ✓ | S |
| Open an app | S | S | F | B | ✗ | S | ✓ | S |
| Show this screen | S | ? | — | S | ✗ | S | ✓ | S |
| Be a Bluetooth keyboard | S | ? | ? | ✗ | ✗ | S | S⁶ | ?⁷ |
| Read and answer notifications | S | — | — | ✗ | — | ✗ | — | — |
| Plugins | ✓ | ? | — | F | — | ✓ | ✓ | ✓ |
| Timers and alarms | S | — | F | — | — | — | — | — |
| Run commands | — | — | — | — | — | ✓ | ✓ | ✓ |
| Starts with the device | ✓ | ✓ | ✓ | ✗ | ✗ | S | S | S |

1. The Apple Watch can't run xenon-core, so it has no tools. You only ask from it, by voice or text, and another device answers. Not tried on a real Apple Watch yet.
2. Phones with a 64-bit Arm chip.
3. Macs with Apple silicon. Not built for Intel Macs.
4. Before you can talk, turn off "Answer only my voice" on the Model page. It starts on, and teaching xenon your voice doesn't work on Windows or Linux yet.
5. Same as note 4. On Linux on Arm (arm64), voice is built in but not confirmed yet.
6. For Android devices, not for an iPhone.
7. Written, but not tried on a real device yet.
8. Small models only. On older iPhones, such as the SE, it runs on the processor, so it's slower.

Every feature, the permission each one needs, and the store builds: **[what works where](docs/platforms.md)**.

## Why some devices can do less

Each OS sets its own rules for what an app may do.

- **iPhone.** iOS doesn't let any app act on other apps, and it pauses xenon whenever xenon isn't on screen. Two of your other devices get around this. A **Bluetooth keyboard** types and taps on the iPhone. A **doorbell**, a Bluetooth signal from a nearby device of yours, is written to wake xenon up, but hasn't been tried on a real iPhone yet ([how](docs/platforms.md#reaching-an-iphone)).
- **Apple Watch.** It can't run xenon-core, the shared library inside the other apps. So it runs a smaller xenon of its own: you can ask from it, but it has no tools.
- **Windows** can't be an iPhone's Bluetooth keyboard ([why](docs/platforms.md#why-some-devices-can-do-less)).

Other gaps just aren't built yet, such as reading notifications on Windows or Linux. The full list is in [why some devices can do less](docs/platforms.md#why-some-devices-can-do-less).

## How it works

Say you talk into your watch and ask for a list in Notepad on your laptop. Your phone is the **answering device**: the one whose model handles the chat.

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

1. Every device runs an app made for its OS. Inside every app but the Apple Watch's is xenon-core, the shared library, and every device joins your network.
2. Each device picks its own model, or lets another device answer for it. A watch always lets another device answer.
3. The model picks a **tool**: one action on a device, such as "open an app" or "tap". A tool for the laptop runs on the laptop, with the laptop's own permissions. The phone never reaches into the laptop's apps itself.
4. The tool reports what it did. If it acted on a screen, it also sends back how the screen looks now, so the model can check its work.
5. Your devices talk to each other directly, encrypted. xenon's server signs you in, decides which devices are in your network, and helps them find each other. When two devices can't connect directly, it passes their traffic on, still encrypted. An Apple Watch's traffic always goes through it.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/media/modules-dark.svg">
  <img alt="How xenon is built. Each device runs an app made for its OS (Kotlin on Android, TV and Wear OS; Swift on iPhone and Mac; C# on Windows and Linux) with xenon-core inside. On the Mac it is opened up: xenon-core holds network, chats, thinking, tools, control, screen, plugins, files and voice, and meets the app through bind. The devices talk to each other directly, encrypted. xenon's server signs you in, keeps the device list, gives join codes, and passes traffic on, still encrypted, only when two devices can't connect directly. The Apple Watch runs Swift with a small Rust core of its own, has no xenon-core, and always goes through the server. Only the answering device talks to your model: an API key, a ChatGPT plan, your own model server, a model on the device, or, from the next release, a model lent by another device." src="docs/media/modules-light.svg" width="100%">
</picture>
<p align="center"><sub>How xenon is built: every device but the Apple Watch runs xenon-core inside an app made for its system. The devices talk to each other directly where they can, xenon's server helps them meet, and only the answering device talks to your model.</sub></p>

More, with diagrams: [architecture](docs/architecture.md).

## The code

xenon lives in five public repositories: this one, with the overview and the docs, and four with code.

| Repository | What it is |
|---|---|
| [xenon-core](https://github.com/heyxenon/xenon-core) | the shared Go library inside every app except the Apple Watch's: network, chats, tools, plugins, voice, screens and model calls, plus the app's text, icons and look |
| [xenon-android](https://github.com/heyxenon/xenon-android) | Android phone and tablet, TV and Wear OS, in Kotlin |
| [xenon-apple](https://github.com/heyxenon/xenon-apple) | Mac, iPhone and iPad, and Apple Watch, in Swift |
| [xenon-desktop](https://github.com/heyxenon/xenon-desktop) | Windows and Linux, in C# |

Each app repository includes xenon-core in its `core/` folder.

## Docs and help

- [What works where](docs/platforms.md): every feature, device and build, with permissions and limits
- [Architecture](docs/architecture.md): how the parts fit together
- [Plugins](docs/plugins.md)
- [Vision](docs/VISION.md): what xenon is for, and the goals behind its decisions
- [Roadmap](docs/ROADMAP.md): how to read the roadmap board, and where each theme is heading
- [Support](docs/SUPPORT.md): where to ask, and how to report a bug
- [Contributing](CONTRIBUTING.md) · [Security](SECURITY.md) · [Code of conduct](CODE_OF_CONDUCT.md)

## Licence

Copyright (C) 2026 Gokul Adethya and Indresh P.

xenon is free software under the [GNU Affero General Public License v3.0](LICENSE). The software it builds on, and their licences, are in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
