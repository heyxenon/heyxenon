import SwiftUI

// MainView is Xenon's window: signing in and joining the network, and once
// this device is on it, the devices and the chat.
struct MainView: View {
    let device: Device

    var body: some View {
        Group {
            if let error = device.error {
                JoinFailed(error: error, tryAgain: device.restart)
            } else if let link = device.link {
                SignIn(link: link)
            } else if device.name != nil {
                Joined(device: device)
            } else {
                ProgressView("Joining your network…")
                    .frame(maxWidth: .infinity, maxHeight: .infinity)
                    .background(Color.canvas)
            }
        }
        .tint(.accent)
    }
}

// SignIn asks the person to sign in, which joins this device to their
// network.
private struct SignIn: View {
    let link: URL

    var body: some View {
        VStack(spacing: Space.l) {
            Mark(size: 72)
                .padding(.bottom, Space.s)
            Text("Sign in to xenon")
                .font(.title2.bold())
            Text("Sign in on each of your devices to join them together. Then ask xenon from any of them.")
                .foregroundStyle(.secondary)
            Link("Sign in", destination: link)
                .buttonStyle(.borderedProminent)
                .controlSize(.large)
                .padding(.top, Space.s)
        }
        .multilineTextAlignment(.center)
        .frame(maxWidth: 420)
        .padding(Space.xl)
        .frame(maxWidth: .infinity, maxHeight: .infinity)
        .background(Color.canvas)
    }
}

// JoinFailed says why this device couldn't join the network.
private struct JoinFailed: View {
    let error: String
    let tryAgain: () -> Void

    var body: some View {
        ContentUnavailableView {
            Label("Couldn't join your network", systemImage: "wifi.exclamationmark")
        } description: {
            Text(error)
        } actions: {
            Button("Try again", action: tryAgain)
                .buttonStyle(.borderedProminent)
        }
        .background(Color.canvas)
    }
}

// Joined is the window once this device is on the network: a sidebar of
// pages, and the page picked in it. On iPhone the sidebar is a list that
// the pages open from, and the chat shows first.
private struct Joined: View {
    enum Page: Hashable {
        case devices, model
    }

    let device: Device
    @State private var page: Page?
    @State private var column = NavigationSplitViewColumn.detail

    var body: some View {
        NavigationSplitView(preferredCompactColumn: $column) {
            List(selection: $page) {
                NavigationLink(value: Page.devices) {
                    Label("Devices", systemImage: "laptopcomputer.and.iphone")
                }
                NavigationLink(value: Page.model) {
                    Label("Model", systemImage: "cpu")
                }
            }
            .navigationTitle("xenon")
        } detail: {
            switch page {
            case .devices:
                DevicesPage(name: device.name ?? "", peers: device.peers)
            case .model:
                ModelPicker(models: device.models, provider: device.provider, model: device.model, keySaved: !device.needsModel, onPicked: device.use)
            case nil:
                chat
            }
        }
        .onAppear {
            if device.needsModel {
                page = .model
            }
        }
    }

    private var chat: some View {
        ChatView(chat: device.chat, gate: device.gate)
            .padding(Space.xl)
            .frame(maxWidth: .infinity, maxHeight: .infinity, alignment: .topLeading)
            .background(Color.canvas)
    }
}
