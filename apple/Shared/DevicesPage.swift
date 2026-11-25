import SwiftUI

// DevicesPage shows this device's name on the network, and the network's
// other devices with whether each is online.
struct DevicesPage: View {
    let name: String
    let peers: [Device.Peer]

    var body: some View {
        Form {
            Section {
                Label("This is \(name)", systemImage: thisDeviceSymbol)
                    .font(.headline)
            } footer: {
                Text("Your other devices see it by this name.")
            }
            Section {
                ForEach(peers) { peer in
                    PeerRow(peer: peer)
                }
                if peers.isEmpty {
                    Text("No other devices yet")
                        .foregroundStyle(.secondary)
                }
            } header: {
                Text("Other devices")
            } footer: {
                if peers.isEmpty {
                    Text("Sign in to xenon on your other devices, and ask xenon from any of them.")
                }
            }
        }
        .formStyle(.grouped)
        .navigationTitle("Devices")
    }
}

// PeerRow is one of the network's other devices.
private struct PeerRow: View {
    let peer: Device.Peer

    var body: some View {
        LabeledContent {
            HStack(spacing: Space.xs) {
                Image(systemName: "circle.fill")
                    .imageScale(.small)
                    .foregroundStyle(peer.online ? Color.ok : Color.secondary)
                    .accessibilityHidden(true)
                peer.online ? Text("Online") : Text("Offline")
            }
        } label: {
            Label(peer.name, systemImage: peer.symbol)
        }
        .accessibilityElement(children: .combine)
    }
}

#if os(macOS)
private let thisDeviceSymbol = "laptopcomputer"
#else
private let thisDeviceSymbol = "iphone"
#endif
