# xenon

xenon does what you ask on your devices, the way you would. It runs on Android and Wear OS, iPhone, Apple Watch and Mac, and Linux and Windows. Every device of one person joins one private network, and any of them can answer a chat or press on another.

Each app is native and bundles the Go library in `shared/libxenon`, which holds the network, the chats, the tools and the model calls. The apps draw the screens and do what only the OS lets them do.

## Build

`shared/libxenon/build.sh` builds the Go side for an app. It needs Go, and gomobile for Android and Apple.

Android and Wear OS:

```sh
shared/libxenon/build.sh android
cd android && ./gradlew assembleDebug
```

Mac, iPhone and Apple Watch. The watch app also needs `apple/build-watch-core.sh`, which builds its Rust core:

```sh
shared/libxenon/build.sh apple
(cd common/generate && go run .)
cd apple && xcodegen
```

Then build `apple/Xenon.xcodeproj` in Xcode.

Linux and Windows:

```sh
shared/libxenon/build.sh desktop
cd desktop && dotnet build
```

The look, icons, words, logo and font come from `common/` and are generated during the build. They are gitignored, so edit `common/`, not the generated files.

## Folders

- [`android/`](android/README.md): the Android phone and Wear OS apps.
- [`apple/`](apple/README.md): the Mac, iPhone and Apple Watch apps.
- [`desktop/`](desktop/README.md): the Linux and Windows app.
- [`shared/libxenon/`](shared/libxenon/README.md): the Go library every app uses.
- [`shared/llama/`](shared/llama/README.md): the `llama-server` build for local models.
- [`common/`](common/README.md): what every app shares: words, icons, look, logo and font.
