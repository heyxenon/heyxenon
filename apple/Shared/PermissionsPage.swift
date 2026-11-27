import SwiftUI

// Lists what xenon may use here, checking every second because the system's
// own screens grant it.
struct PermissionsPage: View {
    @State private var granted: Set<Access> = []

    var body: some View {
        Form {
            Section {
                ForEach(Access.allCases, id: \.self) { access in
                    LabeledContent {
                        if granted.contains(access) {
                            Text(Words.Common.on)
                        } else {
                            Button(Words.Common.turnOn) {
                                Task { await access.ask() }
                            }
                        }
                    } label: {
                        Text(access.title)
                        Text(access.lets)
                    }
                }
            } footer: {
                Text(Words.Permissions.also)
            }
        }
        .formStyle(.grouped)
        .navigationTitle(Words.Permissions.title)
        .task {
            while !Task.isCancelled {
                granted = Set(Access.allCases.filter(\.granted))
                try? await Task.sleep(for: .seconds(1))
            }
        }
    }
}
