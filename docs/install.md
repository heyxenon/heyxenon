# Install xenon

xenon runs on Android and Wear OS, iPhone, Apple Watch, Mac, Linux and Windows. It has no store listing yet, so today you build it from source: see [build.md](build.md). Signed release downloads for Android, Linux, Mac and Windows arrive with self-update, which publishes them at <https://heyxenon.com/files/>. Nothing in this repository links a download before that.

## Per platform

| Platform | How to get it today |
|---|---|
| Android phone | Build `assembleSideDebug` or `assemblePlayDebug` and install the APK. Remote control of the phone exists only in the `side` build. |
| Wear OS | Build the `watch` app and install it on the watch. |
| iPhone, Apple Watch | Build `apple/Xenon.xcodeproj` in Xcode and run it on your device, with your own Apple developer team. There is no App Store or TestFlight listing yet. |
| Mac | Build the `XenonMac` target in Xcode. |
| Linux | Build `desktop` with `dotnet build`. |
| Windows | Build `desktop` on Windows with `dotnet build -r win-x64`. |

## Join your network

Every device of one person joins one private network. A new device joins in one of two ways.

By sign-in. Open xenon on the device, press Sign in and finish in the browser that opens. Do the same on each device and they find each other. The sign-in goes to the Headscale server named by `controlUrl` in [`shared/libxenon/xenon.json`](../shared/libxenon/xenon.json).

By code, for a device with no browser, such as an Apple Watch. The new device shows a six-digit code. On a device already in your network, open Devices, press Add a device and type the code. A code works once and lasts 10 minutes. The server that does this is [`xenon-join`](../shared/libxenon/cmd/xenon-join/README.md).

To use your own network, run your own Headscale and the servers in [`cmd/`](../shared/libxenon/cmd/README.md), and change the URLs in `xenon.json` before you build.
