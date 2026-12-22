# What works where

This page takes xenon one feature at a time: what it does, which of your devices have it, what you need to set up first, and why some devices can do less. Each section starts with a few lines of plain explanation, then a table with one column per kind of device.

A mark in a cell tells you how well that feature works there. A small number points to a note just under the table, where the notes are grouped by topic, so you can jump straight to the device you care about. If you only want the big picture, read the paragraphs and skip the tables. How it all works inside is in [architecture](architecture.md).

## What xenon does

- **[Joining](#joining).** Your devices join one network, **your network**. Only they can reach each other.
- **[Asking and chats](#asking-and-chats).** Type or talk on any device. Your phones, tablets and computers each keep a copy of every chat.
- **[The model](#the-model).** Each device picks the AI that answers.
- **[Voice](#voice).** Talk, say "Hey xenon", or talk through another device.
- **[Ask here, act there](#ask-here-act-there).** Ask on one device, and xenon opens apps, reads the screen, taps and types on another.
- **[Everyday tools](#everyday-tools).** Timers, calendar, notifications, files, media and more.
- **[Screens and control](#screens-and-control).** See another device's screen, and take control of it yourself.
- **[Reaching an iPhone](#reaching-an-iphone).** Another device of yours acts as the iPhone's Bluetooth keyboard.
- **[Plugins](#plugins).** Small automations xenon writes for you.
- **[Updates and privacy](#updates-and-privacy).** Updates, usage counts, and how answers are marked as coming from AI.

Also on this page: [devices and builds](#devices-and-builds), [store builds (coming)](#store-builds-coming), [permissions](#permissions) and [why some devices can do less](#why-some-devices-can-do-less).

## How to read the tables

| Mark | Meaning |
|:-:|---|
| ✓ | works |
| S | needs a setup or permission from you first |
| F | only while xenon is open |
| B | needs another device of yours |
| ✗ | the OS doesn't allow it |
| ⊘ | left out of store builds |
| ○ | coming (written, not released yet) |
| — | not built yet (not an OS limit) |
| ? | not confirmed yet |

A "?" usually means the code is written, but nobody has tried it on a real device yet.

Wherever a table says iPhone, read iPad too: an iPad runs the iPhone app. We haven't tried it on an iPad yet, nor the Apple Watch app or the doorbell on a real device, and Wear OS watches haven't been tried on the current version yet. The tables describe what you can get today, which is the direct download, or on iPhone and Apple Watch, the build from source ([devices and builds](#devices-and-builds)). The store builds change a few things, so they get [their own section](#store-builds-coming).

If you're on Linux, two terms come up in the notes. Your computer runs one of two display systems: X11, or the newer Wayland, which asks you once before any app may see or control the screen. And x86_64 means an Intel or AMD chip, while arm64 means an Arm chip.

## Joining

A device with a browser joins your network when you **sign in**. A TV or a watch has no browser, so it shows a **join code** instead: six digits, or eight from the next release, good once, for 10 minutes. You type that code on a device that's already in your network, under Devices › Add a device.

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Sign in | join by signing in, in a browser | ✓ | — | — | ✓ | — | ✓ | ✓ | ✓ |
| Join code | join with a code typed on another device | — | B | B | — | ?⁶ | — | — | — |
| Add a device | type another device's join code | ✓ | ?¹ | — | ✓ | — | ✓ | ✓ | ✓ |
| Remove a device | take another device out of your network | ✓ | ?¹ | — | ✓ | — | ✓ | ✓ | ✓ |
| Leave | this device leaves your network | ✓ | ?¹ | ✓ | ✓ | — | ✓ | ✓ | ✓ |
| Delete your account | delete your whole network and sign-in | ○² | ○² | — | ✓ | — | —³ | —³ | —³ |
| Same device after a reinstall | joins again as the same device | S⁴ | S⁵ | — | ? | ? | ? | ? | ? |

**On a TV.** ¹ You do this from the TV's Devices page. Nobody has tried it with a TV remote yet.

**Deleting your account.** ² Coming, in both the direct download and the store builds. ³ It isn't built in the Mac, Windows and Linux downloads; the Mac App Store build (coming) has it.

**Reinstalling.** ⁴ Turn on Google backup. ⁵ Turn on Google backup. That works for Android TV and Google TV, but not Fire TV, which has no Google Play services.

**Apple Watch.** ⁶ Written, but not tried on a real Apple Watch yet.

Lost a device, or given one away? Use **Remove a device**. To come back, it has to join again from scratch, by signing in or with a new join code. When a device **leaves** on its own, it first copies its chats to one of your devices that's online.

## Asking and chats

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Type to ask | chat with xenon by typing | ✓ | — | — | ✓ | ?¹ | ✓ | ✓ | ✓ |
| Keeps every chat | a copy of every chat, on this device | ✓ | ✓² | ✓² | ✓ | — | ✓ | ✓ | ✓ |
| Quick-ask panel | a small window over what's on screen | S³ | — | — | — | — | ✓⁴ | ✓⁵ | ✓⁶ |

**Watches and TVs.** ¹ The Apple Watch asks one question at a time and sends it to the device that answers for it (the **answering device**, see [the model](#the-model)). It keeps no chats. Not tried on a real Apple Watch yet. ² TVs and Wear OS watches keep the chats, but have no screen that shows them.

**The quick-ask panel.** ³ On Android, make xenon the phone's digital assistant. It then opens the way your phone opens its assistant, for example by holding the power button. ⁴ On a Mac the shortcut is ⌥⇧Space, and you can change it. ⁵ On Windows it's Alt+Shift+Space. ⁶ On Linux it's Alt+Shift+Space too. On Wayland it works only where Linux lets an app have a shortcut while another app is in front.

One device answers a chat at a time. When you send a message, it goes to whichever device answered last. If that device isn't in the middle of answering, and yours has a model of its own, the chat moves over to you: it follows you around. If the other device is busy, it keeps the chat and answers. And if it can't be reached within 10 seconds, your device takes over, as long as it has its own model. If it doesn't, the chat shows the other device as offline ([how](architecture.md#chats-on-every-device)).

You can't attach files to a message.

## The model

The **model** is the AI that reads what you ask and decides what to do. xenon doesn't come with one. You pick one on the Model page, in one of four ways (five from the next release), and each device picks for itself. A device can also let **another device answer**: it hands what you ask to that device, the **answering device**, which uses its own model.

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| API key | an AI provider, such as OpenAI, with your key | ✓ | — | — | ✓ | — | ✓ | ✓ | ✓ |
| ChatGPT plan | sign in with ChatGPT; no key needed | ✓ | — | — | ✓ | — | ✓ | ✓ | ✓ |
| Your own model server | Ollama, LM Studio or a similar server | ✓ | — | — | ✓ | — | ✓ | ✓ | ✓ |
| Model on this device | one of five open models, a 0.7 GB to 24 GB download | ✓¹ | — | — | ✓² | — | ✓³ | ✓ | ✓ |
| A model on another device | use a model that another of your devices runs | ○ | — | — | ○ | — | ○ | ○ | ○ |
| Another device answers | this device's questions go to another device | ✓ | — | B⁴ | ✓ | ?⁴ | ✓ | ✓ | ✓ |

**Which chips.** ¹ Phones with a 64-bit Arm chip. ³ Macs with Apple silicon; there's no build for Intel Macs.

**iPhone.** ² Small models only. On older iPhones, such as the SE, it runs on the chip's processor rather than its graphics, so it's slower. The second-smallest model (Qwen3-VL 2B) doesn't fit on an iPhone with 3 GB of memory.

**Watches.** ⁴ This is the only way a watch gets its answers. The Apple Watch app hasn't been tried on a real watch yet.

Your own model server can be anything that speaks OpenAI's or Anthropic's API. A model on this device downloads once, and from then on runs right there on the device. From the next release, a device can also use a model that another of your devices runs on itself.

## Voice

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Talk | press the mic and speak | S¹ | — | B² | S | ?² | S³ | S⁴ | S⁵ |
| "Hey xenon" | say it to start talking | S⁶ | — | — | F | — | S³ | S⁴ | S⁵ |
| Answer only my voice | xenon answers only the voice you taught it | ✓¹ | — | —⁷ | ✓ | —⁷ | ✓³ | —⁸ | —⁸ |
| Talk through another device | when another device answers, your voice goes to it | ✓ | — | ✓² | ✓ | ?² | ✓ | ✓ | ✓ |
| Natural voice | a more human voice, about 100 MB | ✓¹ | — | — | — | — | ✓³ | ✓ | ✓⁹ |
| "Talk to xenon" in Siri | start talking from Siri | — | — | — | ✓ | — | — | — | — |

**Phones and Macs.** ¹ Phones with a 64-bit Arm chip. ³ Macs with Apple silicon; there's no build for Intel Macs. ⁶ Phones with a 64-bit Arm chip. After the phone restarts, tap xenon's notification once so it starts listening again.

**Watches.** ² A watch talks only through another device. The Apple Watch app hasn't been tried on a real watch yet. ⁷ xenon doesn't learn your voice on a watch, so when you talk through one, the answering device answers anyone.

**Windows and Linux.** ⁴ Teaching xenon your voice doesn't work on Windows yet, but "Answer only my voice" starts on. So before you can talk, turn it off; the setting is on the Model page. ⁵ The same on Linux. On arm64, voice is built in but not confirmed yet. ⁸ Teaching xenon your voice is built, but doesn't work here yet. ⁹ The natural voice needs an x86_64 computer.

Your voice turns into text right on the device. When you talk through another device, your voice travels to the answering device, inside your network, and its spoken reply comes back. If you've taught xenon your voice, a voice print goes along too, so the answering device knows it's you. A voice print isn't a recording: it's a set of numbers that describe how you sound.

## Ask here, act there

A **tool** is one action xenon can take on a device, such as opening an app, tapping or setting a timer. Your devices can use each other's tools, so you ask on one device and xenon acts on another. The tool always runs on its own device, with that device's own permissions.

Which devices can you ask from? See the Type to ask and Talk rows above.

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Your other devices can act on it | they use this device's tools | ✓ | ✓ | ✓ | ✓ | ✗¹ | ✓ | ✓ | ✓ |
| Use apps | read the screen, tap, type, swipe or scroll | S² | S³ | — | B⁴ | ✗ | S⁵ | ✓ | S⁶ |
| Open an app | open an app by name | S⁷ | S⁸ | F | B⁴ | ✗ | S⁷ | ✓ | S⁹ |
| App windows | list windows, bring one forward | — | — | — | — | — | S⁷ | ✓ | S¹⁰ |
| Run commands | a shell command, up to 2 minutes | — | — | — | — | — | ✓ | ✓ | ✓ |
| Safety guard | won't tap on permission or password prompts | ✓ | ? | — | — | — | ✓ | ✓ | ✓ |
| Skills | remembers what it learned about an app | ✓ | ✓ | — | ✓ | — | ✓ | ✓ | ✓ |

**Apple Watch.** ¹ The Apple Watch can't run xenon-core, so it has no tools. You only ask from it, by voice or text.

**Android and Mac.** ² Turn on Accessibility for xenon. On Android 13 and later, a direct download first needs "Allow restricted settings" in xenon's app info. ⁵ On a Mac, Accessibility and Screen Recording. ⁷ Accessibility.

**TVs.** ³ On a TV, xenon reads the screen, types and presses the remote's buttons; it doesn't tap or swipe. On Android TV and Google TV, turn on Accessibility. On Fire TV, allow screen capture once, and xenon then pairs itself with Fire TV's remote service, the same one Amazon's phone remote app uses. There, xenon gets a picture of the screen, not its buttons and fields. ⁸ Android TV and Google TV need Accessibility; Fire TV needs no setup.

**iPhone.** ⁴ iOS doesn't let any app act on other apps. Another device of yours does it instead, as the iPhone's Bluetooth keyboard ([reaching an iPhone](#reaching-an-iphone)).

**Linux.** ⁶ Turn on accessibility in your Linux settings. On Wayland, also allow screen and input once, when Linux asks. ⁹ Turn on accessibility in your Linux settings. ¹⁰ Turn on accessibility in your Linux settings. Bringing a window forward on Wayland isn't confirmed yet.

To read a screen, xenon takes a picture of it, along with a list of its buttons and fields and their text. **Use apps** also covers several steps in one go, plus dragging and zooming where the device allows. The **safety guard** keeps xenon off permission and password prompts; those are for you. The one exception is Android's question about sharing the screen, which xenon answers itself when another of your devices asks to watch. And a **skill** is a note xenon writes about an app once it has worked out how to use it, then reads the next time.

**Your devices trust each other.** xenon doesn't ask you before one of your devices acts on another, or before it runs a command. It checks with you only before it removes a plugin, runs an Apple Shortcut, or adds to an iPhone's calendar or reminders. The OS may still show its own prompts.

## Everyday tools

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Read and answer notifications | other apps' notifications: read, reply, dismiss | S¹ | — | — | ✗ | — | ✗ | — | —² |
| Post a notification | xenon's own, with buttons and a reply box | S³ | — | — | S | — | S | ✓ | ✓⁴ |
| Timers and alarms | set a timer or an alarm | S⁵ | — | F | — | — | — | — | — |
| Calendar and reminders | read and add events and reminders | S | — | — | S⁶ | — | — | — | — |
| Contacts | find a contact's number and email | — | — | — | S | — | — | — | — |
| Where am I | your location and the place's name | S⁷ | — | — | S | — | — | — | — |
| Shortcuts | run an Apple Shortcut | — | — | — | ✓⁸ | — | ✓⁸ | — | — |
| Lock the screen | lock the device | S⁹ | — | — | ✗ | — | S¹⁰ | ✓ | ✓ |
| Media | play, pause, next, previous | ✓ | — | — | — | — | S¹¹ | ✓ | ✓ |
| Do Not Disturb | turn it on or off | S¹² | — | — | — | — | — | — | ✓¹³ |
| Ring when lost | ring loud, even on silent | S¹⁴ | — | — | — | — | — | — | — |
| Vibrate | buzz the device | ✓ | — | ✓ | F | — | — | — | — |
| Heart rate and steps | read them from the watch | — | — | S | — | — | — | — | — |
| TV remote | press the remote's buttons, set the volume | — | S¹⁵ | — | — | — | — | — | — |
| Device state | battery, locked or not, the app in front | ✓ | — | ✓ | ✓ | — | ✓ | ✓ | ✓ |
| Send files | to another device, up to 512 MB | S¹⁶ | ✓¹⁷ | — | ✓¹⁸ | — | ✓ | ✓ | ✓ |
| "Needs your OK" | shows when a permission is missing | ✓ | ✓ | ✓¹⁹ | ✓ | — | ✓ | ✓ | ✓ |

**What Android asks for.** ¹ Notification access. ³ The Notifications permission, on Android 13 and later. ⁵ Accessibility, which lets xenon open the clock from the background. ⁷ Location "all the time". ⁹ Accessibility, on Android 9 and later. ¹² Do Not Disturb access. ¹⁴ Notifications (Android 13 and later) and full-screen alerts (Android 14 and later). ¹⁶ All-files access. Without it, xenon sends only files in its own folder.

**Linux.** ² Plugins hear new notifications arrive, but xenon can't read or answer them. ⁴ The reply box appears only where Linux supports one. ¹³ GNOME only.

**iPhone and Mac.** ⁶ xenon asks you before it adds an event or reminder. ⁸ xenon asks you first, and an iPhone switches to the Shortcuts app. ¹⁰ The Mac needs Accessibility. ¹¹ Accessibility too, and the Mac can't pause. ¹⁸ Only files in xenon's own folder, which you see in the Files app.

**TVs.** ¹⁵ The buttons need Accessibility on Android TV and Google TV, and the screen capture from [ask here, act there](#ask-here-act-there) on Fire TV. The volume needs nothing. ¹⁷ Only files in xenon's own folder.

**Wear OS.** ¹⁹ While xenon is open, a Wear OS watch skips the "Needs your OK" card and asks for the permission straight away.

xenon's own notifications can have up to 3 buttons. Ring when lost uses a full-screen alert. Tap "Not now" on "Needs your OK", and xenon waits 30 minutes before it asks again.

Where do files you receive end up? On a Mac, Windows or Linux, in Downloads. On Android 11 and later, in a xenon folder inside Downloads; on older Android, in xenon's own folder. On an iPhone, in xenon's folder in the Files app.

## Screens and control

You can **see a screen** of another device, live, and **take control** of it: you tap, type and click on it yourself, with your mouse, keys or fingers. (When xenon does the tapping for you, that's **use apps**, above.) The device being watched always shows who's watching, with a Stop button.

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| See a screen | see another device's screen, live | ✓ | ?¹ | — | ✓ | — | ✓ | ✓ | S² |
| Show this screen | let your other devices see this one | S³ | ? | —⁴ | S⁵ | ✗ | S⁶ | ✓ | S⁷ |
| Take control | use your mouse, keys or touch on it | ✓ | ?¹ | — | ✓⁸ | — | ✓ | ✓ | ✓ |
| Be controlled by your other devices | let them take control here | S⁹ | ?¹⁰ | —⁴ | B¹¹ | ✗ | S⁹ | ✓ | S¹² |
| Who sees this screen | a banner or menu, with Stop | ✓ | ? | — | ✓ | — | ✓ | ✓ | ✓ |

**TVs.** ¹ From the TV's Devices page. Nobody has tried it with a TV remote yet. ¹⁰ Android TV and Google TV, with Accessibility on; not confirmed yet. Not Fire TV.

**Linux.** ² Needs GStreamer's H.264 decoder ([what Linux needs](#devices-and-builds)). ⁷ Nothing to set up on X11. On Wayland, allow once when Linux asks. Showing your screen also needs GStreamer's H.264 encoder ([what Linux needs](#devices-and-builds)). ¹² Nothing to set up on X11. On Wayland, allow once when Linux asks.

**Android and Mac.** ³ Android asks each time. With Accessibility on, xenon opens itself and answers for you; without it, you open xenon and allow. ⁶ The Mac asks for Screen Recording, once. ⁹ Accessibility.

**Watches.** ⁴ xenon doesn't share or control a watch's screen.

**iPhone.** ⁵ iOS asks each time, and you tap Start Sharing. A Bluetooth keyboard can tap it for you. ⁸ One finger. ¹¹ Only through a Bluetooth keyboard.

xenon itself never pops up a "may I?" before one of your devices sees or controls another. Only the OS asks: Android each time (xenon answers for you when Accessibility is on), the iPhone each time, the Mac once, and Wayland once. Windows, and Linux on X11, don't ask at all.

## Reaching an iPhone

iOS doesn't let any app act on other apps, and it pauses xenon as soon as xenon leaves the screen. Your other devices get around both:

- A **Bluetooth keyboard.** One of your devices acts as the iPhone's Bluetooth keyboard and mouse. You pair it once in the iPhone's Bluetooth settings, where it shows up under that device's own Bluetooth name. Then you turn on AssistiveTouch, the iPhone setting that lets a mouse tap the screen; the app shows you how. From then on, xenon types and taps on the iPhone through it.
- A **doorbell.** This is a Bluetooth signal a nearby device of yours sends to wake xenon on a paused iPhone. Nobody has tried the doorbell on a real device yet, so its rows show "?".

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Be a Bluetooth keyboard | type and tap on another device | S¹ | ?² | ?² | ✗ | ✗ | S³ | S⁴ | ?⁵ |
| Be controlled by a Bluetooth keyboard | another device types and taps here | B | ? | — | B⁶ | — | ? | ? | ? |
| Ring an iPhone's doorbell | wake xenon on a nearby iPhone | ?⁷ | ? | ? | — | — | ?³ | ?⁸ | ? |
| Hear the doorbell | wake when a device of yours rings | — | — | — | ?⁹ | — | — | — | — |

**Android.** ¹ The Nearby devices permission, and Android 9 or later. ⁷ The Nearby devices permission.

**Not confirmed yet.** ² It's written for TVs with Bluetooth, and for watches whose Bluetooth can act as a keyboard, but nobody has confirmed it works. ⁵ Written, but nobody has tried Linux as a Bluetooth keyboard on a real device yet.

**Mac.** ³ The Bluetooth permission.

**Windows.** ⁴ Windows can be the keyboard for Android devices, but not for an iPhone ([why](#why-some-devices-can-do-less)). ⁸ It's written to ring the doorbell anyway, to wake xenon on the iPhone. To act on the iPhone, another device still has to be its keyboard.

**iPhone.** ⁶ Pair once, and turn on AssistiveTouch. ⁹ Bluetooth, "always".

Here's what happens when another of your devices wants to see and use the iPhone:

1. If xenon on the iPhone isn't answering, a nearby device rings its doorbell, and xenon wakes up.
2. The Bluetooth keyboard opens xenon: Cmd+Space, "xenon", Enter.
3. It taps Start Sharing, so the iPhone's screen shows up on your other device.
4. xenon types and taps on the iPhone through the keyboard, and sees each result.

xenon skips what isn't needed: it rings only if xenon there doesn't answer, and opens xenon only if it isn't already in front. Without a Bluetooth keyboard among your devices, it can't bring the iPhone's screen up at all. If the iPhone is the answering device for a chat and isn't answering, only steps 1 and 2 happen.

Two things to know. **The iPhone has to be unlocked**: if xenon isn't open 15 seconds after the keyboard tried, the device that asked tells you the iPhone may be locked. And **the keyboard lets go** 2 minutes after its last key or tap, so the iPhone gets its own keyboard back.

## Plugins

A **plugin** is a small automation xenon writes when you ask, like "when my battery drops below 20%, remind me to charge". A new plugin stays off until you turn it on.

Plugins come in two kinds. A **code plugin** is a short program. A **thinking plugin** is a prompt the model answers each time the plugin runs.

What starts a plugin is its **trigger**: a time, the battery, a place, and so on. Another app, or a command, can also start one by sending it a **signal**.

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Plugins | automations xenon writes for you | ✓ | ?¹ | — | F² | — | ✓ | ✓ | ✓ |
| Pause all | one switch pauses every plugin, everywhere | ✓ | ?¹ | — | ✓ | — | ✓ | ✓ | ✓ |
| Signals | another app or a command starts a plugin | ✓³ | ? | — | ✓⁴ | — | ✓⁴ | ✓⁵ | ✓⁵ |

**TVs.** ¹ Written to run on a TV, but not confirmed yet. The TV has no Plugins page of its own; its plugins show up on your other devices' Plugins pages.

**iPhone.** ² Only while xenon is open, or when a place trigger wakes it. iOS can't wake xenon on a timer, so a plugin started only by time moves to one of your Android phones that's online, or else to a computer, and runs there.

**Sending a signal.** ³ On Android, any app can send the `dev.xenon.SIGNAL` broadcast (a message any Android app can send). You can turn this off. ⁴ On iPhone and Mac, use the "Tell xenon" action in Shortcuts. ⁵ On Windows and Linux, run `Xenon.Desktop signal <name> [text]`. On Linux it's at `/usr/lib/xenon/Xenon.Desktop`.

Each plugin lives on one device and runs there. But the Plugins page on any phone or computer lists the plugins on all your devices, and you can turn on, run or remove any of them from there. **Pause all** is one switch every device follows; while it's on, Run now still works.

Every device that runs plugins has these triggers: a time (at least 15 minutes apart), Run now, your reply to the plugin's notification, a signal, and one of your devices coming online or going offline. On Android 12 and later, time triggers need the Exact alarms permission. The rest depend on what each OS tells apps:

| Trigger | Android | iPhone | Mac | Windows | Linux |
|---|:-:|:-:|:-:|:-:|:-:|
| A notification arrives or goes away | S¹ | ✗ | ✗ | — | ✓² |
| Battery or power | ✓ | F | ✓ | ✓ | ✓³ |
| Screen locked or unlocked | ✓ | ✗ | ✓ | ✓ | ✓ |
| A place | S⁴ | S⁵ | S⁵ | — | — |
| Bluetooth | S⁶ | ✗ | — | — | — |
| Do Not Disturb | S¹ | ✗ | — | — | — |
| Motion | ✓⁷ | ✗ | — | — | — |

**Android.** ¹ Notification access. ⁴ Location "all the time". ⁶ Nearby devices, on Android 12 and later. ⁷ Where the phone has a motion sensor.

**Linux.** ² Arrivals only. ³ On laptops.

**iPhone and Mac.** ⁵ Location "always".

So plugins can't run away with things, they have limits:

- A plugin can use only the tools it lists. It can never write or remove plugins, show a screen, run a command or run a Shortcut.
- A code plugin runs for at most 2 minutes, and keeps at most 1 MB of its own data.
- A thinking plugin asks the model at most once every 5 minutes, unless you run it yourself.
- Plugins can start each other, up to three in a row; a fourth is stopped, and a loop is refused.
- A run that's skipped as too soon, or refused, shows up in the list with the reason.
- If a notification starts a plugin, what the notification said doesn't go to your other devices: that run can't use them. A thinking plugin can still pass it to this device's own model, which may be an AI provider.

## Updates and privacy

| Feature | What it does | Android | TV | Wear OS | iPhone | Apple Watch | Mac | Windows | Linux |
|---|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Updates itself | checks once a day, and gets a newer version | ✓¹ | ? | —² | —³ | —³ | ✓⁴ | ✓⁵ | ✓⁶ |
| Starts with the device | runs in the background after a restart | ✓ | ✓ | ✓ | ✗ | ✗ | S⁷ | S⁷ | S⁷ |
| Usage counts | off until you turn them on | S | — | — | —¹⁰ | — | S | S | S |
| Answers come from AI | a first screen about AI; answers marked as AI | ○⁸ | — | ○⁹ | ✓ | ✓ | — | — | — |
| Report an answer | send a bad answer to xenon | ○⁸ | — | — | ✓ | — | — | — | — |

**Updating.** ¹ You press Restart to update. On Android 12 and later, once xenon has updated itself one time, later updates install by themselves while xenon isn't open. ² On a Wear OS watch, install the new version yourself. ³ Built from source, so build it again to update. ⁴ The Mac installs updates by itself. ⁵ On Windows, installed copies only, and you press Restart to update. ⁶ On Linux, the installed .deb only: you press Restart to update, and Linux asks for your password.

**Starting up.** ⁷ Turn on "Open at login".

**Coming.** ⁸ Coming, in both the direct download and the store builds. ⁹ Coming: a short first screen only.

**Usage counts.** ¹⁰ A build from source sends no usage counts.

On Android, Windows and Linux, xenon skips its daily check on mobile data or other connections you pay for by use (metered), unless you tap Check for updates.

The first screen, "Answers come from AI", tells you where your questions go (the AI provider you chose, the answering device, or this device's own model), and that AI can be wrong. Report an answer sends that answer and your note to xenon, which keeps it for 30 days. The General page links to the privacy policy (coming).

Usage counts go to Google Analytics. Each one carries a random ID (a new one every time you turn counts on), the OS, the kind of device, the app version, the language, and the country from your language setting. They never carry chat text, files or names.

## Devices and builds

| Device | Needs | How you get it | Store build |
|---|---|---|---|
| Android phone or tablet | Android 7.1 | direct download | Google Play build: coming |
| TV: Android TV, Google TV, Fire TV | Android 7.1 | direct download | Google Play build, not for Fire TV: coming |
| Wear OS watch | Wear OS 3 | direct download | Google Play build: coming |
| iPhone or iPad | iOS 17 | build from source | App Store build: coming |
| Apple Watch | watchOS 10 | comes with the iPhone app | with the App Store build: coming |
| Mac | macOS 15 | direct download | Mac App Store build: coming |
| Windows | Windows 10 (version 2004) or later, x64 | direct download | none |
| Linux | a .deb, for Intel or AMD (x86_64) or Arm (arm64) computers | direct download | none |

**What Linux needs.** To show its screen, GStreamer's H.264 encoder, `x264enc`; to see another screen, its H.264 decoder, `avdec_h264`. On Debian and Ubuntu you'll find them in `gstreamer1.0-plugins-ugly` and `gstreamer1.0-libav`. Without the natural voice, xenon speaks through Linux's own speech (`spd-say`).

## Store builds (coming)

The **store builds** are the Google Play build (for Android phones, tablets, Android TV and Wear OS watches) and the App Store build (for iPhone and iPad with the Apple Watch, and for the Mac). They're coming: written, but not released yet, and nobody has tried them on a real device. Windows and Linux won't have one.

**The big rule: a store build never reads or taps the screen of the device it's installed on.** The one exception: the Google Play build can open an app, for any of your devices, while xenon is open on it. Except on the Mac, you can still show that screen to your other devices. A store build still uses that device's other tools, such as timers and media, and it works on all your other devices as usual. The reason is the stores themselves: Google Play limits apps that act on other apps through Accessibility, and the App Store keeps each app in a sandbox, away from other apps.

Here's each store build next to the version you can get today:

| Feature | Android or TV: direct download | Google Play build | iPhone: build from source | App Store build |
|---|:-:|:-:|:-:|:-:|
| Use apps on this device | S | ⊘ | B | B¹ |
| Open an app on this device | S | F² | B | B¹ |
| Be controlled by your other devices | S | ⊘³ | B | B¹ |
| Show this screen | S | S⁴ | S | S |
| Lock the screen | S | ⊘ | ✗ | ✗ |
| Read and answer notifications | S | S⁹ | ✗ | ✗ |
| Timers and alarms | S | F | — | — |
| Where am I | S | ?⁵ | S | S⁵ |
| Place triggers | S | ⊘ | S | S |
| Send files | S | S⁶ | ✓⁶ | ✓⁶ |
| Plugins | ✓ | S⁷ | F | S⁷ |
| Starts with the device | ✓ | ✓ | ✗ | ✗ |
| Safety guard | ✓ | ⊘ | — | — |
| TV remote | S | ⊘⁸ | — | — |
| Updates itself | ✓ | from Google Play | build again | from the App Store |

**The iPhone.** ¹ Only your other devices can, through a Bluetooth keyboard; the iPhone's own xenon never does. The App Store build shows you how to pair the keyboard, but skips the AssistiveTouch step, and whether taps work without it isn't confirmed yet.

**The Google Play build.** ² Only while xenon is open on that device. On a TV, your other devices can open an app only while xenon is in front there. ³ Not confirmed yet: whether another device's Bluetooth keyboard can still control it. ⁴ Android asks each time, and xenon can't answer for you here: you open xenon and allow. ⁹ xenon asks you before it answers or dismisses one.

**Location and files.** ⁵ Only while xenon is in use. On the Google Play build, that isn't confirmed yet. ⁶ On the Google Play build, files in folders you choose once, and a photo you pick. On the iPhone, only files in xenon's own folder.

**Plugins and the TV remote.** ⁷ A plugin turns on only on its own device, after xenon shows you its code or prompt, its tools and its triggers. Other devices can't turn it on, and Run now works only while it's on. ⁸ The buttons are left out; the volume stays.

The Google Play build for Wear OS has no heart rate or steps. Your other devices can open apps on the watch only while xenon is open there. The Apple Watch runs the same code in both builds.

The Mac App Store build never reads, clicks or types on that Mac, and doesn't show its screen. It has no Bluetooth keyboard or doorbell, and the App Store updates it. It reads files only in folders you choose.

Everything else stays the same: chats, voice, the model choices, ask here and act there, being a Bluetooth keyboard, seeing screens, skills, calendar and contacts. Store builds don't run Shortcuts and send no usage counts. On Google Play, ring when lost shows a notification instead of a full-screen alert. Your other devices just get no tool from a store build that reads or taps its screen.

The Google Play build is a separate app with its own app id, so it never updates into the direct download, or back. If you install both on one phone, they treat each other as one device, so the Google Play build can't ask the direct download beside it to tap that phone's screen. This hasn't been tried on a real phone yet.

**When the store builds ship, update xenon on all your devices.** Newer versions tell each other which device every request comes from. Older versions don't, so they won't be able to see or control your other devices' screens, and a store build won't act on them.

## Permissions

xenon asks for a permission the first time a tool needs it, on the device where the tool runs. Until you allow it, that device shows "Needs your OK". The names below are the ones you'll see, either in the OS or on xenon's Permissions page.

| Device | Permission | For |
|---|---|---|
| Android | Accessibility | using apps, opening an app, being controlled, locking the screen, timers from the background |
| Android | Digital assistant | the quick-ask panel |
| Android | Notifications (Android 13 and later) | xenon's own notifications, ring when lost |
| Android | Full-screen alerts (Android 14 and later) | ring when lost |
| Android | Notification access | reading notifications; notification and Do Not Disturb triggers |
| Android | Do Not Disturb access | turning Do Not Disturb on or off |
| Android | Location "all the time" | where am I, place triggers |
| Android | Nearby devices (Android 12 and later) | being a Bluetooth keyboard, ringing an iPhone's doorbell, Bluetooth triggers |
| Android | Exact alarms (Android 12 and later) | time triggers |
| Android | Local network (Android 17 and later) | reaching your devices on the same Wi-Fi |
| Android | Calendar | calendar and reminders |
| Android | Microphone | voice |
| Android | Screen capture, each time | show this screen |
| Android | All-files access | sending any file |
| TV | Accessibility (Android TV, Google TV) | using apps, opening an app, the TV remote's buttons, being controlled |
| TV | Screen capture, once (Fire TV) | using apps, the TV remote's buttons |
| Wear OS | Body sensors, physical activity | heart rate and steps |
| Wear OS | Microphone | talking through another device |
| iPhone | Calendar, Reminders, Contacts, Location | those tools |
| iPhone | Location "always" | place triggers |
| iPhone | Microphone | voice |
| iPhone | Notifications | xenon's own notifications |
| iPhone | Bluetooth, "always" | hearing the doorbell |
| iPhone | Local network | reaching your devices on the same Wi-Fi |
| Apple Watch | Microphone | talking through another device |
| Mac | Accessibility | using apps, opening an app, app windows, being controlled, locking the screen, media |
| Mac | Screen Recording | using apps, show this screen |
| Mac | Bluetooth | being a Bluetooth keyboard, ringing an iPhone's doorbell |
| Mac | Location "always" | place triggers |
| Mac | Microphone | voice |
| Mac | Notifications | xenon's own notifications |
| Mac | Downloads folder | receiving files from your other devices |
| Mac | Local network | reaching your devices on the same Wi-Fi |
| Mac | "Open at login" | starting with the Mac |
| Windows | "Open at login" | starting with Windows |
| Linux | Accessibility, in Linux settings | using apps, opening an app, app windows |
| Linux | Screen and input, once, on Wayland | using apps, show this screen, being controlled |
| Linux | "Open at login" | starting with Linux |

The Google Play build (coming) leaves out Accessibility, Location "all the time", all-files access and full-screen alerts, and on Wear OS body sensors and physical activity. The App Store build (coming) asks for Location "always" only when a place trigger needs it. The Mac App Store build (coming) leaves out Accessibility, Screen Recording and Bluetooth.

## Why some devices can do less

Some limits are the OS's own rules, and no app can get past them. Others just aren't built yet.

The OS doesn't allow it:

- **iPhone and iPad.** iOS doesn't let any app read or act on other apps, so a Bluetooth keyboard is the only way in. It also pauses xenon whenever xenon isn't on screen, so you can reach the iPhone only while xenon is open, or after a doorbell wakes it. A locked iPhone can't be opened. iOS asks each time before the screen is shown, and xenon sees only the files in its own folder. An iPhone can't be a Bluetooth keyboard, either.
- **Apple Watch.** xenon-core, the shared library inside the other apps, can't run on watchOS. So the watch runs a smaller xenon of its own: you can ask from it, but it has no tools, no voice of its own, and keeps no chats. It reaches your network through xenon's server.
- **Windows.** It can't be an iPhone's Bluetooth keyboard. Windows gives an app's Bluetooth keyboard no name, and iPhones only list keyboards that have one.
- **Mac.** It can't read other apps' notifications.
- **Fire TV.** There's no Google Play. Fire TV also keeps Accessibility off for other apps, so xenon sees the screen as a picture and acts through the TV's remote service.
- **Store builds (coming).** They keep to the stores' rules, as in [store builds](#store-builds-coming).

Not built yet:

- **Wear OS watch.** xenon doesn't share or control a watch's screen, and the watch doesn't update itself. It talks only through another device.
- **Windows and Linux.** Reading other apps' notifications. Teaching xenon your voice is built, but doesn't work here yet.
- **Intel Macs.** The Mac app isn't built for them.
- **Android phones without a 64-bit Arm chip.** Voice and a model on the device.
- **Computers.** Deleting your account, except in the Mac App Store build (coming).
