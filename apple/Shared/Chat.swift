import SwiftUI
import Xenon

// One chat per launch. TODO: chat list, history, voice.
@Observable
final class Chat {
    @Observable
    final class Turn: Identifiable {
        let text: String
        var thought = ""
        var reply = ""
        var error: String?
        var done = false

        init(text: String) {
            self.text = text
        }
    }

    private let id = UUID().uuidString
    var turns: [Turn] = []
    var answering: Bool { turns.last.map { !$0.done } ?? false }
    @ObservationIgnored var xenon: BindXenon?

    func ask(_ text: String) {
        let turn = Turn(text: text)
        turns.append(turn)
        do {
            let args = try JSONSerialization.data(withJSONObject: ["chat": id, "text": text])
            _ = try xenon?.call("ask", args: String(decoding: args, as: UTF8.self))
        } catch {
            turn.error = error.localizedDescription
            turn.done = true
        }
    }

    func stop() {
        _ = try? xenon?.call("stop", args: "{}")
    }

    func onEvent(_ topic: String, _ body: Data) {
        guard let turn = turns.last, let json = try? JSONSerialization.jsonObject(with: body) as? [String: Any] else { return }
        switch topic {
        case "step":
            for part in json["parts"] as? [[String: Any]] ?? [] {
                let text = part["text"] as? String ?? ""
                if part["thought"] as? Bool == true {
                    turn.thought += text
                } else {
                    turn.reply += text
                }
            }
        case "done":
            turn.error = json["error"] as? String
            turn.done = true
        default:
            break
        }
    }
}

struct ChatView: View {
    let chat: Chat
    let gate: Gate
    @State private var text = ""

    var body: some View {
        VStack(alignment: .leading, spacing: Space.s) {
            ScrollView {
                LazyVStack(alignment: .leading, spacing: Space.m) {
                    ForEach(chat.turns) { turn in
                        VStack(alignment: .leading, spacing: Space.xs) {
                            Text(turn.text).bold()
                            if !turn.thought.isEmpty {
                                Text(turn.thought).font(.footnote).foregroundStyle(.secondary)
                            }
                            Text(turn.reply)
                            if let error = turn.error {
                                Text(error).foregroundStyle(Color.fail)
                            }
                        }
                    }
                    if !gate.missing.isEmpty && !chat.answering {
                        Button("Continue") {
                            gate.continued()
                            chat.ask("Continue.")
                        }
                    }
                }
            }
            HStack {
                TextField("Message", text: $text)
                    .textFieldStyle(.roundedBorder)
                    .onSubmit(send)
                if chat.answering {
                    Button("Stop", action: chat.stop)
                } else {
                    Button("Send", action: send).disabled(text.trimmingCharacters(in: .whitespacesAndNewlines).isEmpty)
                }
            }
        }
    }

    private func send() {
        let message = text.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !message.isEmpty, !chat.answering else { return }
        chat.ask(message)
        text = ""
    }
}
