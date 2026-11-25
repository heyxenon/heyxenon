package dev.xenon

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.material3.Button
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalUriHandler
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.heading
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.unit.dp
import dev.xenon.design.Space
import dev.xenon.shared.R

// JoinStatus shows how joining the network goes until this phone is on it:
// joining, waiting for the person to sign in, or why it couldn't join.
@Composable
fun JoinStatus(network: Network) {
    val (error, link) = network
    when {
        error != null -> Failed(error)
        link != null -> SignIn(link)
        else -> Joining()
    }
}

@Composable
private fun Joining() {
    Row(verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(Space.m)) {
        CircularProgressIndicator(Modifier.size(16.dp), strokeWidth = 2.dp)
        Text(stringResource(R.string.join_joining), color = MaterialTheme.colorScheme.onSurfaceVariant)
    }
}

// SignIn opens the network's sign-in page in the browser; the phone joins
// once the person has signed in there.
@Composable
private fun SignIn(link: String) {
    val browser = LocalUriHandler.current
    Card(Modifier.fillMaxWidth()) {
        Column(Modifier.fillMaxWidth().padding(Space.l), verticalArrangement = Arrangement.spacedBy(Space.s)) {
            Text(stringResource(R.string.join_sign_in_title), style = MaterialTheme.typography.titleMedium)
            Text(stringResource(R.string.join_sign_in_text), color = MaterialTheme.colorScheme.onSurfaceVariant)
            Button(onClick = { browser.openUri(link) }, Modifier.align(Alignment.End)) {
                Text(stringResource(R.string.join_sign_in))
            }
        }
    }
}

// Failed says the phone couldn't join, and why.
@Composable
private fun Failed(error: String) {
    val colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.errorContainer)
    Card(Modifier.fillMaxWidth(), colors = colors) {
        Column(Modifier.fillMaxWidth().padding(Space.l), verticalArrangement = Arrangement.spacedBy(Space.s)) {
            Text(stringResource(R.string.join_couldnt), style = MaterialTheme.typography.titleMedium)
            Text(error)
        }
    }
}

// DeviceList names this phone and lists the network's other devices.
@Composable
fun DeviceList(name: String, peers: List<Peer>) {
    Column {
        Text(
            stringResource(R.string.devices_this, name),
            Modifier.semantics { heading() },
            style = MaterialTheme.typography.titleMedium,
        )
        if (peers.isEmpty()) {
            Text(stringResource(R.string.devices_alone), Modifier.padding(top = Space.s), color = MaterialTheme.colorScheme.onSurfaceVariant)
        }
        for (peer in peers) {
            PeerRow(peer)
        }
    }
}

// PeerRow is another device, and whether it is online.
@Composable
private fun PeerRow(peer: Peer) {
    val status = stringResource(if (peer.online) R.string.peer_online else R.string.peer_offline)
    val color = if (peer.online) MaterialTheme.colorScheme.onSurface else MaterialTheme.colorScheme.onSurfaceVariant
    val row = Modifier.fillMaxWidth().padding(vertical = Space.m).semantics(mergeDescendants = true) {}
    Row(row, horizontalArrangement = Arrangement.spacedBy(Space.m)) {
        Text(peer.name, Modifier.weight(1f), color = color)
        Text(status, color = MaterialTheme.colorScheme.onSurfaceVariant)
    }
}
