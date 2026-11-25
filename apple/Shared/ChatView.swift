import SwiftUI

// ChatView is the chat on screen: its conversation, or why there is none
// yet, and below it the message box.
struct ChatView: View {
    let chats: Chats
    let gate: Gate
    let needsModel: Bool
    let chooseModel: () -> Void

    private var chat: OpenChat { chats.open }

    var body: some View {
        content
            .frame(maxWidth: .infinity, maxHeight: .infinity)
            .background(Color.canvas)
            .safeAreaInset(edge: .bottom) {
                VStack(spacing: Space.s) {
                    if offersContinue {
                        ContinueCard(missing: gate.missing, proceed: proceed)
                    }
                    if let failure = chat.failure {
                        Label(failure, systemImage: "exclamationmark.circle")
                            .font(.callout)
                            .foregroundStyle(Color.fail)
                            .frame(maxWidth: .infinity, alignment: .leading)
                    }
                    Composer(chat: chat) {
                        Task { await chats.sendDraft() }
                    }
                }
                .frame(maxWidth: 760)
                .padding(Space.m)
                .frame(maxWidth: .infinity)
                .background(Color.canvas)
            }
    }

    @ViewBuilder private var content: some View {
        if chat.loading && chat.entries.isEmpty {
            ProgressView()
        } else if let failure = chat.readFailure {
            ContentUnavailableView("Couldn't open this chat", systemImage: "exclamationmark.bubble", description: Text(failure))
        } else if isEmpty {
            EmptyChat(needsModel: needsModel, chooseModel: chooseModel)
        } else {
            Conversation(chat: chat, thisDevice: chats.thisDevice)
        }
    }

    private var isEmpty: Bool {
        chat.entries.isEmpty && chat.beingAnswered.isEmpty && chat.queue.isEmpty && chat.sending == nil && chat.turn == nil
    }

    // offersContinue says this chat's turn ran here while a tool lacked
    // access, and has ended.
    private var offersContinue: Bool {
        chats.continueIn == chat.id && !gate.missing.isEmpty && !chat.running
    }

    // proceed answers the Continue button: the person allowed what a tool
    // lacked, so Xenon tries again.
    private func proceed() {
        chats.continued()
        Task { await chats.send("Continue.") }
    }
}

// EmptyChat is a chat with nothing in it yet.
private struct EmptyChat: View {
    let needsModel: Bool
    let chooseModel: () -> Void

    var body: some View {
        VStack(spacing: Space.l) {
            Mark(size: 72)
            Text("What should xenon do?")
                .font(.title2)
            if needsModel {
                Text("First, choose the model xenon thinks with.")
                    .foregroundStyle(.secondary)
                Button("Choose a model", action: chooseModel)
                    .buttonStyle(.borderedProminent)
            }
        }
        .multilineTextAlignment(.center)
        .padding(Space.xl)
    }
}

// ContinueCard shows when a tool lacked a permission. Once the person has
// allowed it, Continue has Xenon try again.
private struct ContinueCard: View {
    let missing: [Access]
    let proceed: () -> Void

    var body: some View {
        HStack(spacing: Space.m) {
            Label("xenon needs \(what). Allow it, then continue.", systemImage: "lock")
                .frame(maxWidth: .infinity, alignment: .leading)
            Button("Continue", action: proceed)
                .buttonStyle(.borderedProminent)
        }
        .padding(Space.m)
        .background(Color.container, in: RoundedRectangle(cornerRadius: Radius.card, style: .continuous))
    }

    // what names what's missing, as in "Accessibility and Screen Recording".
    private var what: String {
        missing.map(\.what).formatted(.list(type: .and))
    }
}

// Composer is the message box, with Send, and Stop beside it while a turn
// runs.
private struct Composer: View {
    @Bindable var chat: OpenChat
    let send: () -> Void
    @FocusState private var focused: Bool

    var body: some View {
        HStack(alignment: .bottom, spacing: Space.s) {
            TextField("Ask xenon…", text: $chat.draft, axis: .vertical)
                .textFieldStyle(.plain)
                .lineLimit(1...6)
                .focused($focused)
                .onSubmit(send)
                .padding(.vertical, Space.xs)
            Group {
                if chat.running {
                    Button("Stop", systemImage: "stop.circle.fill") {
                        Task { await chat.stop() }
                    }
                    .keyboardShortcut(.cancelAction)
                }
                if chat.sending != nil {
                    ProgressView()
                        .controlSize(.small)
                        .accessibilityLabel("Sending")
                } else {
                    Button("Send", systemImage: "arrow.up.circle.fill", action: send)
                        .disabled(blank)
                }
            }
            .labelStyle(.iconOnly)
            .buttonStyle(.borderless)
            .font(.title2)
        }
        .padding(.leading, Space.l)
        .padding(.trailing, Space.s)
        .padding(.vertical, Space.s)
        .background(Color.container, in: RoundedRectangle(cornerRadius: Radius.bubble, style: .continuous))
        #if os(macOS)
        .onAppear { focused = true }
        #endif
    }

    private var blank: Bool {
        chat.draft.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty
    }
}
