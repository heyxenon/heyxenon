import SwiftUI

// Page is what the window shows beside the sidebar. No page is a new chat.
enum Page: Hashable {
    case devices, model
    case chat(String)
}

// Sidebar lists the pages and the chats, the one updated last first.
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
        .toolbar {
            ToolbarItem {
                Button("New chat", systemImage: "square.and.pencil", action: newChat)
                    .keyboardShortcut("n")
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

// ChatRow is a chat in the sidebar: its title, and a spinner while it
// answers.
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
