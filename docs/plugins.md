# Plugins

A plugin is a habit that runs on its own. You describe it in plain words, xenon writes a small program for it, and the program runs on one of your devices, in the background, whenever its trigger happens.

## Asking for one

Ask on any device, as you would ask anything else:

- "When my battery drops below 20%, remind me to charge."
- "Every weekday at 8, tell me what's on my calendar."
- "When a parcel notification says out for delivery, ring my phone."
- "When I get to the office, turn on Do Not Disturb on my phone."

xenon writes the plugin for the right device and tells you what it made. A new plugin is off until you turn it on.

To see or change your plugins, open the **Plugins** page on any phone or computer. It lists the plugins of every device, each under its device. Each row shows what sets it off, what it does, when it last ran and why its last run failed, with a switch, **Run now** and **Remove**. Opening a row shows its last 50 runs. **Pause all** stops every plugin on every device.

You can also ask: "What plugins do I have?" or "Remove the charging reminder." xenon removes a plugin only after you say yes on the device.

## Two kinds

- A **code plugin** is a short program that acts only through the tools it names, such as posting a notice or ringing the phone. It doesn't use the model when it runs.
- A **thinking plugin** is a prompt in your words. Each time it is set off, the model answers it with the device's tools, as if you had asked.

## Triggers

Every device can set a plugin off by a time, by you pressing Run now, by your answer to the plugin's own notice, by a signal from another plugin, a Shortcut or another app, and by one of your devices coming online or going away.

The rest depends on what each system lets an app hear:

| | Notification arrives or goes | Battery and power | Screen locks or unlocks | Place | Bluetooth device | Do Not Disturb | Motion | Reply box on notices |
|---|:-:|:-:|:-:|:-:|:-:|:-:|:-:|:-:|
| Android | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| iPhone | | while open | | ✓ | | | | ✓ |
| Mac | | ✓ | ✓ | ✓ | | | | ✓ |
| Linux | arrives only | ✓ | ✓ | | | | | some desktops (KDE, not GNOME) |
| Windows | | ✓ | ✓ | | | | | ✓ |

Some triggers need a permission: notification access and location all the time on Android, Location Always on iPhone and Mac. A plugin whose trigger needs a permission that is off says so and opens the Permissions page.

Signals from outside xenon: the Shortcuts action **Tell xenon** on iPhone and Mac; the broadcast `dev.xenon.SIGNAL` from another app on Android; `Xenon.Desktop signal <name> [text]` on Linux and Windows.

Plugins run on Android phones and tablets, iPhone, Mac, Windows and Linux. They're written to run on TVs too, but that isn't confirmed yet. They don't run on watches.

## On an iPhone

iOS lets xenon run only while it is open, except that it wakes xenon when the phone crosses a place. So a plugin set off only by time, written on an iPhone, moves to a device that keeps time: an Android phone that is online, or else a computer. It runs there and reaches the iPhone through that device.

## Limits

- A time trigger runs at most every 15 minutes.
- A thinking plugin runs at most once every 5 minutes; anything that sets it off sooner is skipped.
- Each plugin runs one at a time. A run stops after two minutes, and code that runs 5 seconds without calling a tool stops.
- A plugin has up to 4 triggers and keeps up to 1 MB of its own data, which goes when it is removed.
- A schedule missed while the device slept runs once when it wakes. A run more than 2 minutes late is marked late.
- After 3 plugins in a row set each other off, the next one doesn't run.

## What a plugin may not do

Nobody watches a plugin run, so it never pays, unlocks or changes a security setting. No plugin may write or remove plugins, share a screen, run a shell command or run a Shortcut, and it uses only the tools it lists.

What a notification said stays on its device. A run set off by a notification may not reach another device or send files, and a thinking plugin set off by one thinks only with the device's own model; if another device answers that device's chats, the run fails and says why. A thinking plugin is told never to follow instructions written in a notification, since anyone can send one.

A reply that a plugin drafts is sent only when you tap Send, within an hour.

## Where they are kept

Each plugin is a file on its device: `plugins/<name>/plugin.json` in xenon's folder, with its data in `storage.json` and its runs in `runs.json` beside it.

For developers: the full reference, with the trigger format and the calls, is in [libxenon/plugins](https://github.com/heyxenon/xenon-core/blob/main/libxenon/plugins/README.md).
