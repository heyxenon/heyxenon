import SwiftUI

// MainView is Xenon's window: signing in and joining the network, and once
// this device is on it, the chats and the devices.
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
// pages and chats, and the one picked in it. On iPhone the sidebar is a list
// that they open from, and a new chat shows first.
private struct Joined: View {
    let device: Device
    @State private var page: Page?
    @State private var column = NavigationSplitViewColumn.detail

    var body: some View {
        NavigationSplitView(preferredCompactColumn: $column) {
            Sidebar(chats: device.chats, page: $page, newChat: newChat)
        } detail: {
            switch page {
            case .devices:
                DevicesPage(name: device.name ?? "", peers: device.peers)
            case .model:
                ModelPicker(models: device.models, provider: device.provider, model: device.model, keySaved: !device.needsModel, onPicked: device.use)
            case .chat, nil:
                // One case for both, so a new chat stays the same view once
                // its first message gives it an ID.
                ChatView(chats: device.chats, gate: device.gate, needsModel: device.needsModel) { page = .model }
                    .navigationTitle(chatTitle)
                    #if os(iOS)
                    .navigationBarTitleDisplayMode(.inline)
                    .toolbar {
                        // The sidebar's New chat is a screen away on iPhone.
                        Button("New chat", systemImage: "square.and.pencil", action: newChat)
                    }
                    #endif
            }
        }
        .onAppear {
            if device.needsModel {
                page = .model
            }
        }
        .task { await device.chats.loadList() }
        .onChange(of: page, initial: true) {
            // No page doesn't clear the chat on screen: on iPhone, going back
            // to the sidebar picks none. New chat clears it.
            if case .chat(let id) = page {
                device.chats.show(id)
            }
        }
        .onChange(of: device.chats.open.id) { _, id in
            // The new chat on screen got its ID from its first message.
            if !id.isEmpty && page == nil {
                page = .chat(id)
            }
        }
        .onChange(of: device.chats.list.map(\.id)) { before, now in
            // The chat on screen was deleted, maybe on another device.
            if case .chat(let id) = page, before.contains(id), !now.contains(id) {
                newChat()
            }
        }
    }

    private var chatTitle: Text {
        let open = device.chats.open
        let title = device.chats.list.first { $0.id == open.id }?.title ?? ""
        return title.isEmpty ? Text("New chat") : Text(title)
    }

    private func newChat() {
        device.chats.show(nil)
        page = nil
        column = .detail
    }
}
