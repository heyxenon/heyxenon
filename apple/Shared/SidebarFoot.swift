import SwiftUI
#if os(macOS)
import ServiceManagement
#endif

// Devices, Model and Permissions, pinned under the chats with a line each on
// how they stand, and the version.
struct SidebarFoot: View {
    let device: Device
    let page: Page?
    let open: (Page) -> Void
    @State private var modelName: String?
    @State private var notAllowed = 0

    var body: some View {
        VStack(alignment: .leading, spacing: Look.Space.xs) {
            Divider()
                .padding(.bottom, Look.Space.xs)
            FootRow(icon: "devices", title: Words.Devices.title, summary: Words.Devices.onlineCount(online), selected: page == .devices) {
                open(.devices)
            }
            FootRow(icon: "model", title: Words.Model.label, summary: modelName ?? Words.Model.chooseWho, selected: page == .model) {
                open(.model)
            }
            FootRow(icon: "permissions", title: Words.Permissions.title, summary: permissions, selected: page == .permissions) {
                open(.permissions)
            }
            Text(Words.App.version(version))
                .font(.look(.caption))
                .foregroundStyle(Look.quiet)
                .padding(.horizontal, Look.Space.m)
                .padding(.top, Look.Space.xs)
        }
        .padding(Look.Space.s)
        .background(.bar)
        .task(id: device.model) { modelName = await device.savedModel()?.model }
        .onAppear(perform: countNotAllowed)
        .onReceive(NotificationCenter.default.publisher(for: appBecameActive)) { _ in countNotAllowed() }
    }

    private var online: Int {
        device.peers.filter(\.online).count
    }

    private var permissions: String {
        notAllowed == 0 ? Words.Permissions.allAllowed : Words.Permissions.offCount(notAllowed)
    }

    private var version: String {
        Bundle.main.object(forInfoDictionaryKey: "CFBundleShortVersionString") as? String ?? ""
    }

    // Counts the same rows the permissions page shows.
    private func countNotAllowed() {
        notAllowed = Access.allCases.filter { !$0.granted }.count
        #if os(macOS)
        if SMAppService.mainApp.status != .enabled {
            notAllowed += 1
        }
        #endif
    }
}

// One page in the foot: its icon, its name, and how it stands.
private struct FootRow: View {
    let icon: String
    let title: String
    let summary: String
    let selected: Bool
    let action: () -> Void

    var body: some View {
        Button(action: action) {
            Label {
                VStack(alignment: .leading, spacing: 2) {
                    Text(title)
                    Text(summary)
                        .font(.look(.caption))
                        .foregroundStyle(Look.quiet)
                        .lineLimit(1)
                }
            } icon: {
                Image(icon)
            }
            .frame(maxWidth: .infinity, alignment: .leading)
            .padding(.horizontal, Look.Space.m)
            .padding(.vertical, Look.Space.s)
            .background(selected ? Look.selection : .clear, in: RoundedRectangle(cornerRadius: Look.Radius.control, style: .continuous))
            .contentShape(Rectangle())
        }
        .buttonStyle(.plain)
        .accessibilityAddTraits(selected ? .isSelected : [])
    }
}
