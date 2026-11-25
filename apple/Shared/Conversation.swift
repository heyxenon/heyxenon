import SwiftUI

// Conversation shows what the chat holds, oldest first, then the running
// turn, the messages waiting for the next one, and one on its way. It keeps
// its end in view as it grows.
struct Conversation: View {
    let chat: OpenChat
    let thisDevice: String // to tell messages queued on other devices

    var body: some View {
        ScrollView {
            LazyVStack(alignment: .leading, spacing: Space.m) {
                ForEach(rows(of: chat.entries)) { row in
                    switch row {
                    case .said(_, let text):
                        Said(text: text)
                    case .reply(_, let text):
                        Reply(text: text)
                    case .work(_, let items):
                        WorkRow(items: items)
                    case .stopped:
                        Label("Stopped.", systemImage: "stop.circle")
                            .font(.caption)
                            .foregroundStyle(.secondary)
                    }
                }
                ForEach(chat.beingAnswered) { message in
                    Said(text: message.text)
                }
                if chat.running {
                    Answering(chat: chat)
                } else if let turn = endedTurn {
                    TurnEnd(turn: turn)
                }
                ForEach(chat.queue) { message in
                    WaitingMessage(text: message.text, status: waiting(message)) {
                        Task { await chat.unqueue(message) }
                    }
                }
                if let message = chat.sendingShown {
                    WaitingMessage(text: message.text, status: Text("Sending…"))
                }
            }
            .frame(maxWidth: 760)
            .padding(Space.l)
            .frame(maxWidth: .infinity)
        }
        .defaultScrollAnchor(.bottom)
        .scrollDismissesKeyboard(.interactively)
    }

    // endedTurn is the last turn, to say how it ended, unless the stopped
    // reply it left already says so.
    private var endedTurn: Turn? {
        guard let turn = chat.turn else { return nil }
        if turn.state == .stopped && chat.entries.last?.stopped == true {
            return nil
        }
        return turn
    }

    // waiting says a message waits, and from which device when it was sent
    // from another one.
    private func waiting(_ message: Queued) -> Text {
        if message.from.isEmpty || message.from == thisDevice {
            return Text("Waiting")
        }
        return Text("Waiting · from \(message.from)")
    }
}

// Row is one thing the conversation shows of the stored entries.
private enum Row: Identifiable {
    case said(id: String, text: String) // the person's message
    case reply(id: String, text: String) // what Xenon wrote
    case work(id: String, items: [WorkItem]) // Xenon's thoughts and tool calls between replies
    case stopped(id: String) // under a reply whose turn was stopped

    var id: String {
        switch self {
        case .said(let id, _), .reply(let id, _), .work(let id, _), .stopped(let id): id
        }
    }
}

// WorkItem is a thought of Xenon's or a tool it called.
private enum WorkItem {
    case thought(String)
    case tool(String)

    var isTool: Bool {
        if case .tool = self {
            return true
        }
        return false
    }

    init?(_ part: Part) {
        if let call = part.functionCall {
            self = .tool(call.name)
        } else if part.thought == true, let text = part.text, !text.isEmpty {
            self = .thought(text)
        } else {
            return nil
        }
    }
}

// rows turns the entries into rows, gathering the thoughts and tool calls
// between replies into one row of work.
private func rows(of entries: [Entry]) -> [Row] {
    var rows: [Row] = []
    for entry in entries {
        for (index, part) in entry.parts.enumerated() {
            let id = "\(entry.id)-\(index)"
            if let item = WorkItem(part) {
                if case .work(let first, let earlier) = rows.last {
                    rows[rows.count - 1] = .work(id: first, items: earlier + [item])
                } else {
                    rows.append(.work(id: id, items: [item]))
                }
            } else if let text = part.text, !text.isEmpty {
                rows.append(entry.author == "user" ? .said(id: id, text: text) : .reply(id: id, text: text))
            }
        }
        if entry.stopped == true {
            rows.append(.stopped(id: "\(entry.id)-stopped"))
        }
    }
    return rows
}

// Said is a message the person sent.
private struct Said: View {
    let text: String

    var body: some View {
        Text(text)
            .textSelection(.enabled)
            .foregroundStyle(Color.onBubble)
            .padding(.horizontal, Space.l)
            .padding(.vertical, Space.s)
            .background(Color.bubble, in: RoundedRectangle(cornerRadius: Radius.bubble, style: .continuous))
            .padding(.leading, Space.xxxl)
            .frame(maxWidth: .infinity, alignment: .trailing)
            .accessibilityLabel(Text("You: \(text)"))
    }
}

// Reply is what Xenon wrote, with its inline Markdown, such as bold and
// links, shown.
private struct Reply: View {
    let text: String

    var body: some View {
        let shown = markdown(text)
        Text(shown)
            .textSelection(.enabled)
            .frame(maxWidth: .infinity, alignment: .leading)
            .accessibilityLabel(Text("xenon: \(String(shown.characters))"))
    }

    private func markdown(_ text: String) -> AttributedString {
        let options = AttributedString.MarkdownParsingOptions(interpretedSyntax: .inlineOnlyPreservingWhitespace)
        return (try? AttributedString(markdown: text, options: options)) ?? AttributedString(text)
    }
}

// WorkRow folds away the work between two replies.
private struct WorkRow: View {
    let items: [WorkItem]

    var body: some View {
        DisclosureGroup {
            VStack(alignment: .leading, spacing: Space.xs) {
                ForEach(items.indices, id: \.self) { index in
                    switch items[index] {
                    case .thought(let text):
                        Text(text).italic()
                    case .tool(let name):
                        Label(shownName(name), systemImage: "wrench.and.screwdriver")
                    }
                }
            }
            .padding(.top, Space.xs)
        } label: {
            summary
        }
        .font(.subheadline)
        .foregroundStyle(.secondary)
    }

    // summary is the one line the work folds into.
    private var summary: Text {
        let tools = items.filter(\.isTool).count
        return tools == 0 ? Text("Thought it through") : Text("Used \(tools) tools")
    }

    // shownName is a tool's name for people: open_app is "Open app".
    private func shownName(_ name: String) -> String {
        let words = name.replacingOccurrences(of: "_", with: " ")
        return words.prefix(1).uppercased() + words.dropFirst()
    }
}

// Answering is the running turn: its thinking, folded away, and the reply
// as they stream in.
private struct Answering: View {
    let chat: OpenChat

    var body: some View {
        VStack(alignment: .leading, spacing: Space.m) {
            if !chat.thinking.isEmpty {
                WorkRow(items: [.thought(chat.thinking)])
            }
            if !chat.reply.isEmpty {
                Reply(text: chat.reply)
            }
            HStack(spacing: Space.s) {
                ProgressView()
                    .controlSize(.small)
                Text("Working on it")
            }
            .font(.subheadline)
            .foregroundStyle(.secondary)
        }
    }
}

// TurnEnd says how the last turn ended, when it didn't simply answer.
private struct TurnEnd: View {
    let turn: Turn

    var body: some View {
        Group {
            switch turn.state {
            case .failed:
                Label {
                    VStack(alignment: .leading, spacing: Space.xs) {
                        Text("xenon couldn't finish that.")
                        if let error = turn.error {
                            Text(error)
                                .font(.caption)
                                .foregroundStyle(.secondary)
                                .textSelection(.enabled)
                        }
                    }
                } icon: {
                    Image(systemName: "exclamationmark.triangle.fill")
                        .foregroundStyle(Color.fail)
                }
            case .stopped:
                Label("Stopped.", systemImage: "stop.circle")
                    .foregroundStyle(.secondary)
            case .away:
                Group {
                    if turn.device.isEmpty {
                        Label("A device went offline while answering.", systemImage: "wifi.slash")
                    } else {
                        Label("\(turn.device) went offline while answering.", systemImage: "wifi.slash")
                    }
                }
                .foregroundStyle(.secondary)
            case .running, .done:
                EmptyView()
            }
        }
        .font(.subheadline)
    }
}

// WaitingMessage is a message not answered yet: one on its way, or one
// queued for the chat's next turn, which the person can take back until that
// turn starts.
private struct WaitingMessage: View {
    let text: String
    let status: Text
    var remove: (() -> Void)?

    var body: some View {
        VStack(alignment: .trailing, spacing: Space.xs) {
            Text(text)
                .padding(.horizontal, Space.l)
                .padding(.vertical, Space.s)
                .background(Color.container, in: RoundedRectangle(cornerRadius: Radius.bubble, style: .continuous))
            HStack(spacing: Space.xs) {
                status
                if let remove {
                    Button("Don't send “\(text)”", systemImage: "xmark.circle.fill", action: remove)
                        .labelStyle(.iconOnly)
                        .buttonStyle(.borderless)
                }
            }
            .font(.caption)
            .foregroundStyle(.secondary)
        }
        .padding(.leading, Space.xxxl)
        .frame(maxWidth: .infinity, alignment: .trailing)
    }
}
