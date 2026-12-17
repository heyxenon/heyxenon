# Install xenon

xenon runs on Android and Wear OS, iPhone, Apple Watch, Mac, Linux and Windows. It has no store listing yet. Signed builds for Android, Mac, Linux and Windows are in a private beta: ask for an invite at <https://heyxenon.com/download/>. iPhone is on request. Or build it from source: see [build.md](build.md).

## Per platform

| Platform | How to get it today |
|---|---|
| Android phone | Build [xenon-android](https://github.com/heyxenon/xenon-android) with `assembleSideDebug` or `assemblePlayDebug` and install the APK. Remote control of the phone exists only in the `side` build. |
| Wear OS | Build the `watch` app and install it on the watch. |
| iPhone, Apple Watch | Build [xenon-apple](https://github.com/heyxenon/xenon-apple) in Xcode and run it on your device, with your own Apple developer team. There is no App Store or TestFlight listing yet. |
| Mac | Build the `XenonMac` target in Xcode. |
| Linux | Build [xenon-desktop](https://github.com/heyxenon/xenon-desktop) with `dotnet build`. |
| Windows | Build [xenon-desktop](https://github.com/heyxenon/xenon-desktop) on Windows with `dotnet build -r win-x64`. |

## Join your network

Every device of one person joins one private network. A new device joins in one of two ways.

By sign-in. Open xenon on the device, press Sign in and finish in the browser that opens. Do the same on each device and they find each other. The sign-in goes to the Headscale server named by `controlUrl` in [`libxenon/xenon.jsonc` in xenon-core](https://github.com/heyxenon/xenon-core/blob/main/libxenon/xenon.jsonc).

By code, for a device with no browser, such as an Apple Watch. The new device shows a six-digit code. On a device already in your network, open Devices, press Add a device and type the code. A code works once and lasts 10 minutes. The server that does this is [`xenon-join`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/cmd/xenon-join).

To use your own network, run your own Headscale and the servers in [`cmd/`](https://github.com/heyxenon/xenon-core/tree/main/libxenon/cmd), and change the URLs in `xenon.jsonc` before you build.
