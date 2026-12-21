# Vision

You shouldn't have to think about which of your devices can do what. Ask whichever one is in reach, by voice or by typing, and the job gets done on the device that can do it, with the apps already on it. That's what xenon is for: one assistant across your own phones, watches, TVs and computers.

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="media/vision-dark.svg">
  <img alt="Eight devices joined into one land. Someone says &quot;write the list in notepad on my pc&quot; to the Wear OS watch in reach, and the Windows PC, the device that can do it, writes the list in Notepad. Below: Yours, Safe to leave alone, On every device you own, Quick and plain, Open to build on." src="media/vision-light.svg" width="100%">
</picture>
<p align="center"><sub>The idea in one picture: you ask on whatever is in reach, here a watch, and the device that can do the job, here a Windows PC, does it.</sub></p>

Today this works best on Android phones and computers. It's slower than it should be, it doesn't yet ask before most risky actions, such as running a command, and an iPhone still needs another of your devices to act on it. The [roadmap](ROADMAP.md) shows how we plan to close those gaps.

## Goals

We use these to decide what to build, and how.

### Yours

Only the devices you add are in your network, and they talk to each other encrypted. Your chats and your voice stay on your devices. What xenon sends to a model goes only to the provider you chose, or nowhere at all if the model runs on a device of yours. The code is open, and you can run your own xenon server.

### Safe to leave alone

You should be able to ask xenon to do something and look away. Before anything that can't be undone, such as sending a message, deleting a file or running a command, xenon should ask you, on the device in your hand. It should treat text it reads on a screen or in a notification as information, not instructions. And you should always be able to see what it's doing, and stop it. Most of this isn't built yet; it's next on the [roadmap](ROADMAP.md#themes).

### On every device you own

Phones, tablets, watches, TVs and computers. Each should do as much as its system allows. Where a system stops one app acting on others, as the iPhone does, another of your devices helps, for example as its Bluetooth keyboard.

### Quick and plain

It should feel like asking someone who's already at that device. Simple requests should finish without a noticeable wait, and longer jobs should show where they are and let you change course. Setting up should stay at one sign-in per device, or a code on a watch or a TV. And xenon should say things plainly, including when something goes wrong.

### Open to build on

Anyone should be able to see how xenon works, and add to it. xenon already writes small plugins for you; we want it to grow into something other people build on too, with plugins they can share and a way for other AI apps to use your devices. Anything built on xenon should follow the same safety rules as xenon itself.

## When goals pull against each other

- **Yours before simple.** Your devices keep your chats in step with each other, rather than a server holding them, even though a server would be simpler to build.
- **Safe before fast.** Asking before a message goes out is worth the second it costs.
- **The system's rules before features.** The store builds, when they come, won't read or tap their own screen, because the stores don't allow it.

## Non-goals

- **Controlling other people's devices.** Every device in your network trusts the others fully, so add only devices you control. Sharing with family and friends is on the roadmap, and only with everyone involved agreeing.
- **Getting around a device's own security.** We won't build ways to unlock a locked phone or to get past password prompts. Those stay with you.
- **Replacing your apps.** xenon works with the apps on your devices. It doesn't ask you to move to new ones.

## Changing this page

Changes to this page go through a pull request. If yours pulls against one of these goals, name the goal and say why it's worth it.
