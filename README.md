# xenon

xenon does what you ask on your devices, the way you would, on Android and Wear OS, iPhone and Mac, Linux and Windows.

## Build

Each app bundles the Go library in `shared/libxenon`. `shared/libxenon/build.sh` builds it, with Go, and gomobile for Android and Apple.

**Android and Wear OS.** Gradle generates the look, icons, words, logo and font on its own.

```sh
shared/libxenon/build.sh android
cd android && ./gradlew assembleDebug
```

**Mac and iPhone.** Generate once before `xcodegen`, so the project includes the files; Xcode regenerates on each build after that.

```sh
shared/libxenon/build.sh apple
apple/stage-llama.sh # llama.cpp and libffi, for the iPhone's local models
(cd common/generate && go run .)
cd apple && xcodegen
```

Then build `apple/Xenon.xcodeproj` in Xcode.

**Linux and Windows.** `dotnet build` generates the look, icons, words, logo and font on its own.

```sh
shared/libxenon/build.sh desktop
cd desktop && dotnet build
```

The look, icons, words, logo and font are generated from `common/` during the build and are gitignored, so edit `common/`, not the generated files.

Translations come from Weblate into `common/words/<language>.json`; only `common/words/en.json` is edited by hand.
