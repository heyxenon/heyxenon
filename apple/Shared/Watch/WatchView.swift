import SwiftUI

// Another device's screen, edge to edge on black, with a bar that
// fades away and comes back with the pointer or a tap.
struct WatchView: View {
    let device: Device
    @State private var barShown = true
    @State private var pokes = 0 // each poke restarts the bar's fade

    private var name: String { device.remote ?? "" }

    var body: some View {
        ZStack(alignment: .bottom) {
            Look.video
            // A new picture for each watch, so nothing of the last one shows.
            Picture(device: device)
                .id(device.watched)
                .opacity(device.watchEnded == nil ? 1 : 0.4)
            if device.watched == nil, device.watchEnded == nil, let controlled = device.controlled {
                Text(Words.Control.noPicture(controlled))
                    .multilineTextAlignment(.center)
                    .foregroundStyle(Look.onPill)
                    .padding()
                    .frame(maxHeight: .infinity)
                    .allowsHitTesting(false)
            }
            if let ended = device.watchEnded {
                Ended(text: ended, close: device.close)
            }
            WatchBar(device: device, name: name)
                .padding(Look.Space.l)
                .opacity(barShown || device.watchEnded != nil ? 1 : 0)
                .animation(.easeOut(duration: Look.Motion.move), value: barShown)
            #if os(iOS)
            if let controlled = device.controlled {
                Typing(device: device, controlled: controlled)
                    .frame(maxHeight: .infinity, alignment: .top)
            }
            #endif
        }
        .font(.look(.body))
        .tint(Look.strong)
        #if os(macOS)
        .onContinuousHover { _ in poke() }
        #else
        .simultaneousGesture(TapGesture().onEnded(poke))
        #endif
        .task(id: pokes) { await fadeBar() }
        .task(id: device.watched) { await giveUpOnSilence() }
    }

    private func poke() {
        barShown = true
        pokes += 1
    }

    private func fadeBar() async {
        try? await Task.sleep(for: .seconds(barFade))
        if !Task.isCancelled {
            barShown = false
        }
    }

    // A screen that sends nothing for 10 seconds isn't coming.
    private func giveUpOnSilence() async {
        guard let watched = device.watched else { return }
        try? await Task.sleep(for: .seconds(10))
        guard !Task.isCancelled, device.watched == watched, !device.picturing else { return }
        device.endWatch(Words.Watching.didntArrive(watched))
    }
}

// The bar: what's on screen, control, full screen on the Mac, and Stop.
private struct WatchBar: View {
    let device: Device
    let name: String

    var body: some View {
        HStack(spacing: Look.Space.m) {
            Text(status)
                .lineLimit(1)
            if device.controlled != nil {
                Button(Words.Watching.stopControlling, action: device.release)
            } else if let peer = device.peers.first(where: { $0.name == name }), device.pressable(peer) {
                Button(Words.Watching.takeControl) { device.takeControl(of: name) }
            }
            #if os(macOS)
            Button(WatchPanel.shared.isFull ? Words.Watching.exitFullScreen : Words.Watching.fullScreen) {
                WatchPanel.shared.toggleFullScreen()
            }
                .keyboardShortcut("f", modifiers: [.control, .command])
            #endif
            Button(Words.Common.stop, action: device.close)
                .foregroundStyle(Look.fail)
        }
        .buttonStyle(.borderless)
        .foregroundStyle(Look.onPill)
        .padding(.horizontal, Look.Space.l)
        .padding(.vertical, Look.Space.s)
        .background(Look.pill, in: Capsule())
    }

    private var status: String {
        if device.controlled != nil {
            return Words.Control.controlling(name)
        }
        return device.picturing ? Words.Watching.screen(name) : Words.Watching.asking(name)
    }
}

// Why the screen stopped coming, over the dimmed last picture.
private struct Ended: View {
    let text: String
    let close: () -> Void

    var body: some View {
        VStack(spacing: Look.Space.m) {
            Text(text)
                .foregroundStyle(Look.onPill)
                .multilineTextAlignment(.center)
            Button(Words.Common.close, action: close)
                .buttonStyle(.primary)
        }
        .padding(Look.Space.xl)
        .frame(maxWidth: .infinity, maxHeight: .infinity)
    }
}

#if os(iOS)
// Types on the device controlled, as Android's remote does: the field sends
// what changes in it, and the buttons press the keys a phone's keyboard lacks.
private struct Typing: View {
    let device: Device
    let controlled: String
    @State private var typed = ""

    var body: some View {
        VStack {
            TextField(Words.Control.typeOn(controlled), text: $typed)
                .textFieldStyle(.roundedBorder)
                .onChange(of: typed) { was, now in
                    let same = zip(was, now).prefix { $0 == $1 }.count
                    for _ in 0..<(was.count - same) { press("backspace") }
                    if now.count > same { device.send(["text": String(now.dropFirst(same))]) }
                }
            HStack {
                Button(Words.Common.back) { press("back") }
                Button(Words.Control.home) { press("home") }
                Button(Words.Control.enter) {
                    press("enter")
                    typed = ""
                }
            }
            .buttonStyle(.bordered)
        }
        .padding(Look.Space.m)
    }

    private func press(_ name: String) {
        device.send(["key": ["name": name, "down": true]])
        device.send(["key": ["name": name, "down": false]])
    }
}

// Touch fades the bar later than the pointer does.
private let barFade = 4.0
#else
private let barFade = 3.0
#endif
