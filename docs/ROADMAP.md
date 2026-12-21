# Roadmap

The roadmap is the [xenon roadmap](https://github.com/orgs/heyxenon/projects/1) board. This page explains how to read it, and where each theme is heading. The goals behind it are in the [vision](VISION.md), and what works today is in [what works where](platforms.md).

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="media/roadmap-dark.svg">
  <img alt="The roadmap's four columns, left to right: Now, being worked on; Next, ready to pick up; Later, where we want to go, not planned yet; Done, shipped. Every card has one of eleven themes. Product: Device control, Cross-device, Speed, Safety, Models, Proactive, Plugins &amp; services, Sharing with others. The project: Research, Community, Infrastructure." src="media/roadmap-light.svg" width="100%">
</picture>
<p align="center"><sub>How the roadmap is laid out: the four statuses a card can have, and the eleven themes every card belongs to, eight about the product and three about the project.</sub></p>

## Reading the board

Every card has a status:

- **Now**: being worked on.
- **Next**: ready to pick up. These are issues, and you're welcome to take one.
- **Later**: where we want to go, but not planned yet. Most are draft cards on the board rather than issues.
- **Done**: shipped.

There are no dates. A card means we want it, not that it will ship. Something ships when it works on real devices, and the order changes as we learn. Maintainers set the order; real use cases in issues and discussions move things up.

Each card also has:

- a **theme**, one of those below;
- an **area**, the part of xenon it touches, named like the `area:` labels on issues;
- a **platform**, the devices it's about. No platform means it's in xenon-core, or it's the same everywhere.

The board has four views: [Board](https://github.com/orgs/heyxenon/projects/1/views/6), [Roadmap](https://github.com/orgs/heyxenon/projects/1/views/7) by theme, [Good first issues](https://github.com/orgs/heyxenon/projects/1/views/8) and [By area](https://github.com/orgs/heyxenon/projects/1/views/9).

## Picking something up

- **A Next issue:** say in the issue that you'd like to take it, then follow [CONTRIBUTING](../CONTRIBUTING.md).
- **A Later card:** start with the discussion linked below for its theme, or open a [feature request](https://github.com/heyxenon/heyxenon/issues/new?template=feature.yml), so we agree on the shape before you write code.
- **Your own idea:** check the board first, then open a feature request or start a thread in [Ideas](https://github.com/heyxenon/heyxenon/discussions/categories/ideas).

Security problems don't go on the board. Report them as [SECURITY.md](../SECURITY.md) says.

## Themes

### What xenon does

**[Device control](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Device+control%22).** What xenon can do on each device, and on more kinds of device. Most of the work is making acting on screens dependable everywhere: tapping by description, reading busy screens, and trying another way to act when one fails. Then closing gaps between platforms, such as calendar and contacts on computers, tools on the Apple Watch, and an iPhone that needs less help from a second device. Discussions: [acting on any screen](https://github.com/heyxenon/heyxenon/discussions/443), [the iPhone](https://github.com/heyxenon/heyxenon/discussions/440).

**[Cross-device](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Cross-device%22).** Features that use several of your devices together. You can already send files, watch and control another device's screen, carry on a chat on another device, ring your phone and talk through another device. Still missing: sharing from any share sheet, one clipboard, your phone's notifications on your laptop or watch, and long tasks that move to whichever device is free. Underneath, two devices can end up with different versions of a chat, and that has to stop. Discussions: [using your devices together](https://github.com/heyxenon/heyxenon/discussions/442), [voice](https://github.com/heyxenon/heyxenon/discussions/444).

**[Speed](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Speed%22).** How long xenon takes to act. Each step on a screen is a full model turn today, so a single click can take seconds. We want to measure first, then cut the waits. The options are collected in [#432](https://github.com/heyxenon/heyxenon/issues/432).

**[Safety](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Safety%22).** What xenon may do without asking, and how you stop it. Today xenon doesn't ask before most actions, and a web page or a message could try to talk the model into something. The first pieces are up next: treating screen and notification text as data ([#422](https://github.com/heyxenon/heyxenon/issues/422)), one approval gate for sending, deleting and running commands ([#423](https://github.com/heyxenon/heyxenon/issues/423)), a written threat model ([#424](https://github.com/heyxenon/heyxenon/issues/424)), and stopping xenon with Esc or a mouse move on computers ([#342](https://github.com/heyxenon/heyxenon/issues/342)). Later: an activity view across devices, undo where it's possible, and approvals sent to the device in your hand.

**[Models](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Models%22).** Which model thinks, and where it runs. xenon already works with an API key, a ChatGPT plan, your own model server or a model on the device, and from the next release, with a model lent by another of your devices. The plan is to give each job the right model: small local models for everyday steps, a bigger one when a turn gets stuck, and models sized to the memory a device really has. [Discussion](https://github.com/heyxenon/heyxenon/discussions/441).

**[Proactive](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Proactive%22).** Help before you ask, and what xenon remembers. Suggestions that wait for your yes, errands that report back when they're done, and one memory you own and can read on every device. All of it depends on the safety work, and on what xenon reads going only to the model you chose. Discussions: [help before you ask](https://github.com/heyxenon/heyxenon/discussions/438), [memory](https://github.com/heyxenon/heyxenon/discussions/439).

**[Plugins & services](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Plugins+%26+services%22).** Building on xenon. Plugins are small automations xenon writes for you, set off by a time, a notification, a place and more. The direction is plugins people can share, longer-running services, mini apps with a page of their own, and access for other AI apps, off by default. Discussions: [building on xenon](https://github.com/heyxenon/heyxenon/discussions/436), [other AI apps](https://github.com/heyxenon/heyxenon/discussions/437).

**[Sharing with others](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Sharing+with+others%22).** Family, friends and guests. Today each network belongs to one person. We want ways to share across networks, such as a link between two named devices, a shared family TV or a model lent to a friend, without giving anyone more than you meant to. [Discussion](https://github.com/heyxenon/heyxenon/discussions/435).

### The project

**[Research](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Research%22).** Work done in the open: how a prompt injection can spread from one device to another, using failed tool calls to propose better tools, and sending our llama.cpp patches upstream.

**[Community](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Community%22).** Docs, the website and contributors. [Good first issues](https://github.com/orgs/heyxenon/projects/1/views/8) are the easiest way in. Beyond them, every claim on the website should be checked on real devices, and help from people with an Apple Watch or an Android TV counts most there.

**[Infrastructure](https://github.com/orgs/heyxenon/projects/1/views/7?filterQuery=theme%3A%22Infrastructure%22).** Builds, CI, releases and servers: a protocol schema that the core and the apps both check, a voice test before dependency updates, small leaks in the Go core, and a command line for xenon.
