# Contributing

Thank you for helping. Bug reports, fixes, features, docs and translations are all welcome.

## Where a change goes

| Change | Repository |
|---|---|
| network, chats, tools, plugins, voice, model calls, words, icons, look | [xenon-core](https://github.com/heyxenon/xenon-core) |
| Android phone, Fire TV, Android TV, Wear OS | [xenon-android](https://github.com/heyxenon/xenon-android) |
| Mac, iPhone, Apple Watch | [xenon-apple](https://github.com/heyxenon/xenon-apple) |
| Windows, Linux | [xenon-desktop](https://github.com/heyxenon/xenon-desktop) |
| the overview and these docs | [heyxenon](https://github.com/heyxenon/heyxenon) |

A change that needs a new xenon-core lands there first; the app's pull request then moves the `core` submodule to it.

## Set up

Clone an app with its core:

```sh
git clone --recurse-submodules https://github.com/heyxenon/xenon-android.git   # or xenon-apple, xenon-desktop
```

After a pull, run `git submodule update` to follow the pinned core. Every repository needs Go 1.27.4 or newer.

| Repository | Also needs | Build | Check before a pull request |
|---|---|---|---|
| xenon-core | gomobile for Android and Apple builds; Docker for `llama-server` | `cd libxenon && go build ./...` | in `libxenon` and `common/generate`: `go test -short ./...`, `gofmt`, `go vet` and `golangci-lint run`; in `libxenon`, also `go vet -tags store ./...` and `go test -short -tags store -run TestStore ./tools/ ./plugins/ ./internal/usage/`; `shellcheck` on the build scripts |
| xenon-android | Android SDK (API 37) with the NDK, JDK 17+, gomobile | `core/libxenon/build.sh android`, then `./gradlew assembleSideDebug` in `android` | `./gradlew :app:lintPlayDebug :app:assemblePlayDebug :watch:assemblePlayDebug :app:testPlayDebugUnitTest && ./check-play.sh` in `android`, and `ktlint` |
| xenon-apple | a Mac with Xcode, XcodeGen, gomobile and CMake; Rust for the watch | `core/libxenon/build.sh apple`, `(cd core/common/generate && go run .)`, `xcodegen` in `apple` | `swift format lint --strict -r apple`; `cargo fmt --check` in `apple/WatchCore`; build `XenonMac`, `XenonMacStore` and `XenonPhone`; `XenonMacStore` must never name Sparkle |
| xenon-desktop | .NET 10 SDK; Docker, for the model server; on Linux GLib, GStreamer and BlueZ | `core/libxenon/build.sh desktop`, then `dotnet build` in `desktop` (`-r win-x64` on Windows) | `dotnet build` with no new warnings, and `dotnet format desktop --verify-no-changes` |

Each repository's README has the full steps.

## Your first pull request

1. Pick an open issue (look for the `good first issue` label), or open one that says what you want to change and why. For a larger change, such as a new kind of tool or a change to the network, wait for a maintainer's reply before you write the code.
2. Make a branch from `main`: `feature/<name>`, `fix/<name>` or `docs/<name>`.
3. Make the change, and run the checks above.
4. Open the pull request. Say what changed and why in a sentence or two, and one line on how you tested it.
5. The first time in each repository, a bot asks you to sign the contributor licence agreement, once, by a comment.

A maintainer answers within about 7 days. Fixes and review comments go into the same pull request, not a new one.

## Code

- Plain code: small functions, plain control flow, names that say what a thing is.
- A comment says why, in one plain line. It does not narrate what the code does or its history.
- Every word the apps show lives in `common/words/en.json` in xenon-core. To translate, edit `common/words/<language>.json` (such as `es.json`, or a new file named by the language's tag) with the same keys, and send a pull request. A word left out shows in English. Generated files are gitignored in the apps. In xenon-core, `libxenon/internal/words/english.go` is generated but committed: after you change `en.json`, run `common/generate` and commit it too.
- Write "xenon" in lower case in the apps and in text.
- Add a test for logic of ours that nothing else checks. Skip tests of thin wrappers or of library behaviour.
- Prefer a maintained library to new code of your own.
- Commit subjects are one line, in conventional form: `feat(plugins): …`, `fix: …`, `docs: …`.

## Licence and the CLA

By sending a pull request you agree that your contribution is licensed under the [AGPL-3.0](LICENSE), and you sign the [contributor licence agreement](CLA.md) once per repository, by a comment the CLA bot asks for. You keep your copyright. The agreement also lets the maintainers license your contribution under other terms, so the project can change its licence later if it ever needs to.

Everyone follows the [code of conduct](CODE_OF_CONDUCT.md). To report a vulnerability, see [SECURITY.md](SECURITY.md).
