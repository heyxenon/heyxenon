import Foundation
import Observation
import Xenon

// The chats, as shared/libxenon/chats/README.md describes them: the calls
// that change them, and the events that tell what changed. Each shape below
// keeps only the fields the screens show.

// Chat is a chat in the list of chats.
struct Chat: Decodable, Identifiable {
    let id: String
    let title: String
    var turn: Turn? // its last turn, which may still be running
}

// Entry is one stored step of a chat: what the person said, or what Xenon
// wrote, thought and called.
struct Entry: Decodable, Identifiable {
    let id: String
    let author: String // "user" or "xenon"
    let parts: [Part]
    let stopped: Bool? // true on what a reply had written when it was stopped
}

// Part is a piece of an entry or a step: text, a thought, or a tool call.
struct Part: Decodable {
    struct Call: Decodable {
        let name: String
    }

    let text: String?
    let thought: Bool?
    let functionCall: Call?
}

// Queued is a message waiting for its chat's next turn.
struct Queued: Decodable, Identifiable {
    let id: String
    let text: String
    let from: String // the device it was sent from
}

// Turn is a turn of a chat, and the device it runs on.
struct Turn: Decodable {
    enum State: String, Decodable {
        case running, done, stopped, failed, away
    }

    let chat: String
    let device: String
    let state: State
    let error: String?
}

// Chats keeps the list of chats and the chat on screen.
@Observable
final class Chats {
    private(set) var list: [Chat] = []
    private(set) var listed = false // the list was read, so empty means no chats
    private(set) var open = OpenChat(id: "", turn: nil, xenon: nil)
    // continueIn is the chat whose turn ran here while a tool lacked access:
    // it offers Continue until that is sent.
    private(set) var continueIn: String?
    // failure says why the list couldn't be read or a chat couldn't be
    // deleted.
    private(set) var failure: String?
    // xenon is set when Xenon starts, and again each time it restarts.
    @ObservationIgnored var xenon: BindXenon? {
        didSet { open.xenon = xenon }
    }
    // gate tells whether a tool lacked access, and thisDevice is this
    // device's name on the network.
    @ObservationIgnored var gate: Gate?
    @ObservationIgnored var thisDevice = ""
    // unsent keeps, by chat, the last message that failed to send; a new
    // chat's is under "". Sending it again keeps its ID, so a device that did
    // get it doesn't answer it twice.
    @ObservationIgnored private var unsent: [String: Queued] = [:]
    // listHeard says a chats event came, which is newer than a list read.
    @ObservationIgnored private var listHeard = false

    @MainActor
    func loadList() async {
        guard let xenon else { return }
        do {
            let read: [Chat] = try await xenon.callInBackground("chats", [:])
            if !listHeard {
                list = read
            }
            listed = true
            failure = nil
        } catch {
            failure = String(localized: "Couldn't load the chats: \(error.localizedDescription)")
        }
    }

    // show puts a chat on screen, or a new one for nil.
    @MainActor
    func show(_ id: String?) {
        let id = id ?? ""
        guard id != open.id else { return }
        let chat = OpenChat(id: id, turn: list.first { $0.id == id }?.turn, xenon: xenon)
        open = chat
        Task { await chat.load() }
    }

    // send sends text to the chat on screen, starting it if it's new. It
    // reports whether the text went.
    @MainActor
    @discardableResult
    func send(_ text: String) async -> Bool {
        let chat = open
        let key = chat.id
        var message = Queued(id: UUID().uuidString, text: text, from: thisDevice)
        if let earlier = unsent[key], earlier.text == text {
            message = earlier
        }
        let sent = await chat.send(message)
        unsent[key] = sent ? nil : message
        return sent
    }

    // sendDraft sends what the person typed in the chat on screen. The
    // message box empties at once, and gets the text back if it didn't go.
    @MainActor
    func sendDraft() async {
        let chat = open
        let text = chat.draft.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !text.isEmpty, chat.sending == nil else { return }
        chat.draft = ""
        let sent = await send(text)
        if !sent {
            chat.draft = chat.draft.isEmpty ? text : text + "\n" + chat.draft
        }
    }

    // continued notes that Continue was sent, so the chat stops offering it.
    func continued() {
        continueIn = nil
        gate?.continued()
    }

    // delete deletes a chat on every device.
    @MainActor
    func delete(_ id: String) async {
        failure = nil
        do {
            try await xenon?.runInBackground("delete", ["chat": id])
        } catch {
            failure = String(localized: "Couldn't delete the chat: \(error.localizedDescription)")
        }
    }

    // onEvent takes an event about the chats, on the main thread.
    func onEvent(_ topic: String, _ body: Data) {
        if topic == "chats" {
            if let chats = try? JSONDecoder().decode([Chat].self, from: body) {
                list = chats
                listed = true
                listHeard = true
                failure = nil
            }
            return
        }
        if topic == "turn", let turn = try? JSONDecoder().decode(Turn.self, from: body) {
            if let index = list.firstIndex(where: { $0.id == turn.chat }) {
                list[index].turn = turn
            }
            // This device runs one turn at a time, so a tool that lacked
            // access here belongs to the turn that just ended here.
            let ranHere = turn.device.isEmpty || turn.device == thisDevice
            if turn.state != .running, ranHere, gate?.missing.isEmpty == false {
                continueIn = turn.chat
            }
        }
        open.onEvent(topic, body)
    }
}

// OpenChat is the chat on screen: what it holds, the reply streaming in,
// and what waits for its next turn.
@Observable
final class OpenChat {
    private(set) var id: String // "" until the first message starts the chat
    private(set) var entries: [Entry] = []
    private(set) var turn: Turn?
    private(set) var queue: [Queued] = []
    // beingAnswered are the messages the running turn took off the queue,
    // shown until their entry is stored.
    private(set) var beingAnswered: [Queued] = []
    // thinking and reply are what the model has thought and written so far,
    // until xenon's entry stores them.
    private(set) var thinking = ""
    private(set) var reply = ""
    var draft = ""
    private(set) var loading: Bool
    // sending is the message on its way, until send answers, which can take
    // up to about 20 seconds when another device runs the chat.
    private(set) var sending: Queued?
    private(set) var readFailure: String? // why the chat couldn't be read
    private(set) var failure: String? // why the last send, stop or unqueue failed
    @ObservationIgnored var xenon: BindXenon?
    // early are the events that came while a new chat's first message was
    // being sent, before the chat had its ID.
    @ObservationIgnored private var early: [(topic: String, body: Data)] = []
    // queueHeard and wholeHeard say a queue event, or a history event with
    // the whole history, came: either is newer than what load reads.
    @ObservationIgnored private var queueHeard = false
    @ObservationIgnored private var wholeHeard = false

    var running: Bool { turn?.state == .running }

    // sendingShown is the message on its way, until it shows as queued or
    // being answered.
    var sendingShown: Queued? {
        guard let sending else { return nil }
        let arrived = (queue + beingAnswered).contains { $0.id == sending.id }
        return arrived ? nil : sending
    }

    init(id: String, turn: Turn?, xenon: BindXenon?) {
        self.id = id
        self.turn = turn
        self.xenon = xenon
        loading = !id.isEmpty // load reads it
    }

    // load reads what the chat holds and what waits for it.
    @MainActor
    func load() async {
        defer { loading = false }
        guard let xenon, !id.isEmpty else { return }
        do {
            let stored: [Entry] = try await xenon.callInBackground("history", ["chat": id])
            let waiting: [Queued] = try await xenon.callInBackground("queue", ["chat": id])
            // Keep what came as events while these were read.
            if !wholeHeard {
                let read = Set(stored.map(\.id))
                entries = stored + entries.filter { !read.contains($0.id) }
            }
            if !queueHeard {
                queue = waiting
            }
        } catch {
            readFailure = error.localizedDescription
        }
    }

    // send sends message to the chat, starting the chat if it's new. It
    // reports whether the message went.
    @MainActor
    func send(_ message: Queued) async -> Bool {
        guard let xenon, sending == nil else { return false }
        sending = message
        failure = nil
        defer {
            sending = nil
            early = []
        }
        do {
            let sent: Sent = try await xenon.callInBackground("send", ["chat": id, "text": message.text, "message": message.id])
            id = sent.chat
            for event in early {
                onEvent(event.topic, event.body)
            }
            return true
        } catch {
            failure = String(localized: "Couldn't send: \(error.localizedDescription)")
            return false
        }
    }

    // stop stops the running turn; what waits for the next one stays.
    @MainActor
    func stop() async {
        failure = nil
        do {
            try await xenon?.runInBackground("stop", ["chat": id])
        } catch {
            failure = String(localized: "Couldn't stop: \(error.localizedDescription)")
        }
    }

    // unqueue takes a waiting message off the queue. It fails once the
    // message's turn has started.
    @MainActor
    func unqueue(_ message: Queued) async {
        failure = nil
        do {
            try await xenon?.runInBackground("unqueue", ["chat": id, "message": message.id])
        } catch {
            failure = String(localized: "Couldn't take it back: \(error.localizedDescription)")
        }
    }

    // onEvent takes an event about a chat, if it's about this one.
    func onEvent(_ topic: String, _ body: Data) {
        let decoder = JSONDecoder()
        guard let chat = try? decoder.decode(About.self, from: body).chat else { return }
        guard chat == id else {
            if id.isEmpty && sending != nil {
                early.append((topic, body))
            }
            return
        }
        switch topic {
        case "turn":
            if let turn = try? decoder.decode(Turn.self, from: body) {
                onTurn(turn)
            }
        case "history":
            if let news = try? decoder.decode(HistoryNews.self, from: body) {
                onHistory(news.entries, whole: news.whole ?? false)
            }
        case "step":
            if let news = try? decoder.decode(StepNews.self, from: body) {
                onStep(news.parts)
            }
        case "queue":
            if let news = try? decoder.decode(QueueNews.self, from: body) {
                queue = news.queue
                queueHeard = true
            }
        default:
            break
        }
    }

    private func onTurn(_ new: Turn) {
        if new.state == .running && !running {
            // The turn takes every waiting message.
            beingAnswered = queue
        }
        if new.state != .running {
            beingAnswered = []
            thinking = ""
            reply = ""
        }
        turn = new
    }

    private func onHistory(_ added: [Entry], whole: Bool) {
        if whole {
            entries = added
            wholeHeard = true
        } else {
            let known = Set(entries.map(\.id))
            entries += added.filter { !known.contains($0.id) }
        }
        if added.contains(where: { $0.author == "user" }) {
            beingAnswered = []
        }
        if added.contains(where: { $0.author == "xenon" }) {
            thinking = ""
            reply = ""
        }
    }

    // onStep adds a piece of the reply as the model writes it: thoughts to
    // the thinking, and text to the reply.
    private func onStep(_ parts: [Part]) {
        for part in parts {
            if part.thought == true {
                thinking += part.text ?? ""
            } else {
                reply += part.text ?? ""
            }
        }
    }

    // The bodies of send's answer and of the events.
    private struct Sent: Decodable {
        let chat: String
    }

    private struct About: Decodable {
        let chat: String
    }

    private struct HistoryNews: Decodable {
        let entries: [Entry]
        let whole: Bool?
    }

    private struct StepNews: Decodable {
        let parts: [Part]
    }

    private struct QueueNews: Decodable {
        let queue: [Queued]
    }
}

extension BindXenon {
    // runInBackground runs a call that answers {}, off the main thread.
    func runInBackground(_ name: String, _ args: [String: String]) async throws {
        let _: Empty = try await callInBackground(name, args)
    }

    private struct Empty: Decodable {}
}
