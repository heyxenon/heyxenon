# xenon

[![checks](https://github.com/heyxenon/xenon/actions/workflows/checks.yml/badge.svg)](https://github.com/heyxenon/xenon/actions/workflows/checks.yml)

xenon does what you ask on your devices, the way you would. It runs on Android and Wear OS, iPhone, Apple Watch and Mac, and Linux and Windows. Every device of one person joins one private network, and any of them can answer a chat or press on another.

Website and downloads: <https://heyxenon.com>

Each app is native and bundles the Go library in `shared/libxenon`, which holds the network, the chats, the tools and the model calls. The apps draw the screens and do what only the OS lets them do.

## One ask, many devices

You are on the couch and your phone is somewhere else in the house. You ask your watch to play a song on the TV, and it plays. Then you ask it to show your laptop's screen, and the laptop's screen appears on the TV too.

![A watch asks xenon to play a song on the TV, then to show a laptop's screen on it](docs/media/watch-to-tv.gif)

[Watch the full clip](docs/media/watch-to-tv.mp4)

- Hands covered in flour? Tell your watch to set a timer, and your phone keeps time.
- From the couch, ask your phone to open Notepad on your laptop and write the shopping list.
- Leaving the house? Ask your watch to lock the laptop you left on the desk.

## Install and build

There is no store listing yet. To try the beta, ask for an invite at <https://heyxenon.com/download/>: it has builds for Android, Mac, Linux and Windows, and iPhone on request. [docs/install.md](docs/install.md) says how to install xenon on each platform and join a device to your network. [docs/build.md](docs/build.md) has the toolchains and commands to build it from source.

The look, icons, words, logo and font come from `common/` and are generated during the build. They are gitignored, so edit `common/`, not the generated files.

## Folders

- [`android/`](android/README.md): the Android phone and Wear OS apps.
- [`apple/`](apple/README.md): the Mac, iPhone and Apple Watch apps.
- [`desktop/`](desktop/README.md): the Linux and Windows app.
- [`shared/libxenon/`](shared/libxenon/README.md): the Go library every app uses.
- [`shared/llama/`](shared/llama/README.md): the `llama-server` build for local models.
- [`common/`](common/README.md): what every app shares: words, icons, look, logo and font.

## More

- [CONTRIBUTING.md](CONTRIBUTING.md), [SECURITY.md](SECURITY.md) and [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md).
- [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md): the software xenon uses and its licences.

## Licence

xenon is free software under the [GNU Affero General Public License v3.0](LICENSE).
