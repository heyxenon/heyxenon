import SwiftUI
import Valet
import Xenon
#if os(macOS)
import ServiceManagement
#endif

@main
struct XenonApp: App {
    @State private var device = Device()

    #if os(macOS)
    // On the Mac, xenon keeps running in the menu bar after its window closes.
    var body: some Scene {
        Window("xenon", id: "xenon") {
            MainView(device: device)
                .task { askToOpenAtLogin() }
        }
        .defaultSize(width: 900, height: 640)
        MenuBarExtra("xenon", systemImage: "sparkle") {
            MenuBarItems()
        }
    }
    #else
    var body: some Scene {
        WindowGroup {
            MainView(device: device)
                .onOpenURL(perform: RunShortcut.returned)
        }
    }
    #endif
}

#if os(macOS)
// askToOpenAtLogin asks the person once whether Xenon opens at login, so the
// Mac's tools stay reachable from their other devices. If registering fails,
// it says why; the person can still add Xenon in System Settings.
@MainActor
private func askToOpenAtLogin() {
    guard !UserDefaults.standard.bool(forKey: "askedToOpenAtLogin") else { return }
    UserDefaults.standard.set(true, forKey: "askedToOpenAtLogin")
    NSApp.activate()
    let alert = NSAlert()
    alert.messageText = String(localized: "Open xenon when you log in?")
    alert.informativeText = String(localized: "So your other devices can reach this Mac.")
    alert.addButton(withTitle: String(localized: "Open at Login"))
    alert.addButton(withTitle: String(localized: "Not Now"))
    guard alert.runModal() == .alertFirstButtonReturn else { return }
    do {
        try SMAppService.mainApp.register()
    } catch {
        NSAlert(error: error).runModal()
    }
}

// MenuBarItems is the menu of Xenon's icon in the menu bar, which stays
// after the window closes.
struct MenuBarItems: View {
    @Environment(\.openWindow) private var openWindow

    var body: some View {
        Button("Open xenon", systemImage: "macwindow") {
            openWindow(id: "xenon")
            NSApp.activate()
        }
        .keyboardShortcut("0")
        Divider()
        Button("Quit xenon", systemImage: "power") {
            NSApp.terminate(nil)
        }
        .keyboardShortcut("q")
    }
}
#endif

// Device runs xenon on this device and keeps what the screen shows.
@Observable
final class Device: NSObject, BindHostProtocol {
    struct Peer: Decodable, Identifiable {
        let name: String
        let os: String // as Tailscale names it: "macOS", "iOS", "android", "windows"…
        let online: Bool
        var id: String { name }

        // symbol is the SF Symbol for the kind of device it is.
        var symbol: String {
            switch os {
            case "macOS": "laptopcomputer"
            case "iOS": "iphone"
            case "android": "candybarphone"
            case "windows", "linux": "desktopcomputer"
            default: "display"
            }
        }

        enum CodingKeys: String, CodingKey {
            case name = "Name"
            case os = "OS"
            case online = "Online"
        }
    }

    var error: String?
    var link: URL?
    var name: String?
    var peers: [Peer] = []
    var needsModel = false // until a model and its key are saved
    let chats = Chats()
    let gate = Gate()
    @ObservationIgnored private var xenon: BindXenon?
    @ObservationIgnored private var knownModels: [Provider] = []

    override init() {
        super.init()
        chats.gate = gate
        start()
    }

    private func start() {
        var settings: [String: Any] = [
            "dir": URL.applicationSupportDirectory.appending(path: "Xenon/network").path,
            "hostname": hostname,
            "label": label,
            "kind": kind,
            "platform": platform,
            "zone": TimeZone.current.identifier,
            "tools": Tools.names,
        ]
        if let provider, let key = try? keys.string(forKey: provider) {
            settings["model"] = ["provider": provider, "name": model ?? "", "key": key]
            needsModel = false
        } else {
            needsModel = true
        }
        var failed: NSError?
        let json = try! JSONSerialization.data(withJSONObject: settings)
        guard let xenon = BindNew(String(decoding: json, as: UTF8.self), self, &failed) else {
            error = failed?.localizedDescription
            return
        }
        self.xenon = xenon
        chats.xenon = xenon
        Thread {
            do {
                try xenon.start()
            } catch {
                DispatchQueue.main.async { self.error = error.localizedDescription }
            }
        }.start()
    }

    // provider and model name the model Xenon uses, once one is saved.
    var provider: String? { UserDefaults.standard.string(forKey: "provider") }
    var model: String? { UserDefaults.standard.string(forKey: "model") }

    // models lists the cloud models Xenon can think with, by provider. The
    // list never changes, so it's read once.
    @MainActor
    func models() async -> [Provider] {
        if knownModels.isEmpty, let xenon, let read: [Provider] = try? await xenon.callInBackground("models", [:]) {
            knownModels = read
        }
        return knownModels
    }

    // use saves the picked model, and its key unless key is empty, which
    // keeps the key saved for the provider. Then it restarts xenon, which
    // reads the model at startup: a running turn stops, and the window
    // shows joining for a moment.
    func use(provider: String, model: String, key: String) throws {
        if !key.isEmpty {
            try keys.setString(key, forKey: provider)
        }
        UserDefaults.standard.set(provider, forKey: "provider")
        UserDefaults.standard.set(model, forKey: "model")
        restart()
    }

    // restart starts xenon afresh: after a new model, to try joining again,
    // or to sign in again once this device has left the network.
    func restart() {
        error = nil
        link = nil
        name = nil
        xenon?.stop()
        start()
    }

    // runTool answers a "tool" event with the tool's result or error. Go also
    // asks "allow" this way; it isn't a tool in the catalogue.
    private func runTool(_ body: Data) {
        guard let call = try? JSONSerialization.jsonObject(with: body) as? [String: Any],
              let id = call["id"] as? String, let name = call["name"] as? String else { return }
        Task { @MainActor in
            var answer: [String: Any] = ["id": id]
            do {
                if name == "allow" {
                    answer["result"] = try allowFiles()
                } else {
                    answer["result"] = try await Tools.run(name, call["arguments"] as? [String: Any] ?? [:], gate: gate)
                }
            } catch {
                answer["error"] = error.localizedDescription
            }
            let json = try! JSONSerialization.data(withJSONObject: answer)
            _ = try? xenon?.call("result", args: String(decoding: json, as: UTF8.self))
        }
    }

    // allowFiles answers Go before it uses a file outside xenon's folder.
    // macOS asks the person for each protected folder by itself; an iPhone app
    // only has its own folder.
    private func allowFiles() throws -> [String: Any] {
        #if os(macOS)
        return [:]
        #else
        throw ToolError("This iPhone only lets Xenon use its own folder.")
        #endif
    }

    func event(_ topic: String?, body: String?) {
        let body = Data((body ?? "").utf8)
        DispatchQueue.main.async { [self] in
            switch topic {
            case "link":
                link = (try? JSONDecoder().decode([String: String].self, from: body))?["link"].flatMap(URL.init(string:))
            case "up":
                link = nil
                name = (try? JSONSerialization.jsonObject(with: body) as? [String: Any])?["Name"] as? String
                chats.thisDevice = name ?? ""
            case "peers":
                peers = (try? JSONDecoder().decode([Peer].self, from: body)) ?? []
            case "removed":
                restart()
            case "chats", "history", "step", "turn", "queue":
                chats.onEvent(topic ?? "", body)
            case "tool":
                runTool(body)
            default:
                break
            }
        }
    }
}

#if os(macOS)
private let hostname = (Host.current().localizedName ?? "mac").lowercased().filter { $0.isLetter || $0.isNumber || $0 == " " }.replacingOccurrences(of: " ", with: "-")
private let label = Host.current().localizedName ?? "Mac"
private let kind = "laptop"
private let platform = "macos"
#else
private let hostname = "iphone"
private let label = UIDevice.current.name
private let kind = "phone"
private let platform = "ios"
#endif

// gomobile returns a non-optional string with an error pointer, which Swift
// doesn't import as throwing.
extension BindXenon {
    func call(_ name: String, args: String) throws -> String {
        var error: NSError?
        let result = call(name, args: args, error: &error)
        if let error {
            throw error
        }
        return result
    }

    // callInBackground runs a call off the main thread, since some calls
    // read a lot or reach another device, and decodes its answer.
    func callInBackground<Answer: Decodable>(_ name: String, _ args: [String: String]) async throws -> Answer {
        let json = String(decoding: try JSONEncoder().encode(args), as: UTF8.self)
        let answer = try await Task.detached { try self.call(name, args: json) }.value
        return try JSONDecoder().decode(Answer.self, from: Data(answer.utf8))
    }
}

// API keys, stored in the Keychain.
let keys = Valet.valet(with: Identifier(nonEmpty: "xenon")!, accessibility: .afterFirstUnlock)
