# Privacy

xenon runs on your devices. This page lists everything that leaves them, and where it goes. It describes the code in [xenon-core](https://github.com/heyxenon/xenon-core) and the apps, which you can read and build yourself.

## Between your own devices

Your devices talk to each other over their own encrypted network (Tailscale, WireGuard). Chats, screens, files, presses and voice between your devices go only to your devices. A device from another network is refused, even if the server's rules were ever wrong.

## The model you choose

When you ask something, the device that answers chats sends the chat, the tools' results and screen pictures to the model you chose:

- **An API key or endpoint:** to that provider, under its terms. With a local endpoint such as Ollama or LM Studio, nothing leaves your network.
- **A subscription you sign in to** (such as a ChatGPT plan): to that provider, with your sign-in. xenon keeps the sign-in in the app's secure storage on the device.
- **A model on the device:** nothing leaves the device.

xenon has no server of its own that sees your chats or your model calls.

## Voice

The wake word, speech-to-text and the check that it is your voice run on the device. Your voice does not leave it, except when a watch or phone streams its mic to your own device that answers chats.

## xenon's servers

- **The network server** (Headscale, at `heyxenon.store`) knows your devices' keys, names and network addresses, so they can find each other, and the email you signed in with. It does not see what your devices send each other.
- **Join by code** (`xenon-join`) adds a device that has no browser, using a code that works once and lasts 10 minutes.
- **The relay** (`xenon-relay`) carries an Apple Watch's connections, since watchOS lets apps make only HTTPS requests. It pipes bytes the watch encrypts end to end and cannot read them.

You can run all three yourself: run Headscale and the servers in [`libxenon/cmd/`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/cmd), and change the addresses in `libxenon/xenon.jsonc` before you build.

## Downloads and updates

- Android outside a store, Windows and Linux read a signed list of releases at `heyxenon.com/files/latest.json` once a day, and download a newer build from it. On a metered network they check only when you press Check for updates. The Mac checks its signed appcast at `heyxenon.com` once a day.
- Voice models and on-device models download from Hugging Face the first time you use them, and are checked against their SHA-256 before use.

## Anonymous usage counts: off by default

xenon can share anonymous usage counts. This is **off** until you turn on **Share anonymous usage** in settings. While it is off, nothing is sent and no count is made. A build without the sending key never sends, whatever the setting.

When it is on, each count goes to Google Analytics, which also receives your IP address and a rough location. Each count carries:

- a random id made on the install, not linked to you, your account or a device name;
- the platform, device kind, app version and language tag;
- the event and its numbers: the app opened or updated, a device joined or left, a daily count of your devices by kind, where the model runs (this device or another), and which sign-in service worked.

It never sends chat text, file names, device names, labels, addresses, keys, accounts or email addresses.

The full list is in [internal/usage](https://github.com/heyxenon/xenon-core/blob/main/libxenon/internal/usage/README.md).

## Nothing else

The apps have no other analytics, ads or crash reporting.

## Questions

Write to contact.us@heyxenon.com.
