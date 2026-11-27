import SwiftUI

// What the window shows beside the sidebar; nil is a new chat.
enum Page: Hashable {
    case devices, model, permissions
    case chat(String)
}

// The pages, then the chats, updated last first.
struct Sidebar: View {
    let chats: Chats
    @Binding var page: Page?
    let newChat: () -> Void
    @State private var deleting: Chat?
    @State private var confirming = false

    var body: some View {
        List(selection: $page) {
            NavigationLink(value: Page.devices) {
                Label("Devices", systemImage: "laptopcomputer.and.iphone")
            }
            NavigationLink(value: Page.model) {
                Label("Model", systemImage: "cpu")
            }
            NavigationLink(value: Page.permissions) {
                Label("Permissions", systemImage: "hand.raised")
            }
            Section("Chats") {
                ForEach(chats.list) { chat in
                    NavigationLink(value: Page.chat(chat.id)) {
                        ChatRow(chat: chat)
                    }
                    .contextMenu {
                        Button("Delete", role: .destructive) { confirmDelete(chat) }
                    }
                    .swipeActions {
                        Button("Delete", role: .destructive) { confirmDelete(chat) }
                    }
                }
                if let failure = chats.failure {
                    Label(failure, systemImage: "exclamationmark.triangle")
                        .foregroundStyle(Color.fail)
                } else if chats.listed && chats.list.isEmpty {
                    Text("No chats yet")
                        .foregroundStyle(.secondary)
                }
            }
        }
        .navigationTitle("xenon")
        .navigationSplitViewColumnWidth(min: 220, ideal: 260)
        .toolbar {
            ToolbarItem {
                Button("New chat", systemImage: "square.and.pencil", action: newChat)
            }
        }
        .confirmationDialog("Delete this chat?", isPresented: $confirming, presenting: deleting) { chat in
            Button("Delete", role: .destructive) { delete(chat) }
        } message: { _ in
            Text("It goes from all your devices.")
        }
    }

    private func confirmDelete(_ chat: Chat) {
        deleting = chat
        confirming = true
    }

    private func delete(_ chat: Chat) {
        if page == .chat(chat.id) {
            newChat()
        }
        Task { await chats.delete(chat.id) }
    }
}

// A chat's title, with a spinner while it answers.
private struct ChatRow: View {
    let chat: Chat

    var body: some View {
        HStack {
            if chat.title.isEmpty {
                Text("New chat")
            } else {
                Text(chat.title)
            }
            Spacer(minLength: Space.s)
            if chat.turn?.state == .running {
                ProgressView()
                    .controlSize(.small)
                    .accessibilityLabel("Answering")
            }
        }
        .lineLimit(1)
    }
}
