package dev.xenon.watch

import android.content.Intent
import android.net.Uri
import android.os.Bundle
import androidx.activity.compose.setContent
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.size
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.graphicsLayer
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.wear.compose.foundation.lazy.TransformingLazyColumn
import androidx.wear.compose.foundation.lazy.TransformingLazyColumnItemScope
import androidx.wear.compose.foundation.lazy.TransformingLazyColumnScope
import androidx.wear.compose.foundation.lazy.items
import androidx.wear.compose.foundation.lazy.rememberTransformingLazyColumnState
import androidx.wear.compose.material3.AppScaffold
import androidx.wear.compose.material3.Button
import androidx.wear.compose.material3.CircularProgressIndicator
import androidx.wear.compose.material3.ListHeader
import androidx.wear.compose.material3.MaterialTheme
import androidx.wear.compose.material3.ScreenScaffold
import androidx.wear.compose.material3.SurfaceTransformation
import androidx.wear.compose.material3.Text
import androidx.wear.compose.material3.lazy.TransformationSpec
import androidx.wear.compose.material3.lazy.rememberTransformationSpec
import androidx.wear.compose.material3.lazy.transformedHeight
import androidx.wear.remote.interactions.RemoteActivityHelper
import dev.xenon.DeviceActivity
import dev.xenon.Network
import dev.xenon.Peer
import dev.xenon.shared.R

class MainActivity : DeviceActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        val app = application as WatchApp
        setContent { WatchTheme { AppScaffold { Screen(app.network) } } }
    }

    // The watch has no Continue button, so the gate is done once DeviceActivity
    // has asked the person.
    override fun onStart() {
        super.onStart()
        (application as WatchApp).gate.continued()
    }

    // Screen shows how joining the network goes, then the network's devices.
    // Its items shrink away at the round screen's edges, as Wear's lists do.
    @Composable
    private fun Screen(network: Network) {
        val (error, link, name, peers) = network
        val list = rememberTransformingLazyColumnState()
        val spec = rememberTransformationSpec()
        ScreenScaffold(list) { padding ->
            TransformingLazyColumn(state = list, contentPadding = padding) {
                when {
                    error != null -> failed(error, spec)
                    link != null -> signIn(link, spec)
                    name == null -> item { Joining(Modifier.shrinking(this, spec)) }
                    else -> devices(name, peers, spec)
                }
            }
        }
    }

    private fun TransformingLazyColumnScope.failed(error: String, spec: TransformationSpec) {
        item { Header(stringResource(R.string.join_couldnt), this, spec) }
        item { Line(error, Modifier.shrinking(this, spec)) }
    }

    // signIn opens the sign-in page on the paired phone, as a watch has no browser.
    private fun TransformingLazyColumnScope.signIn(link: String, spec: TransformationSpec) {
        item { Header(stringResource(R.string.join_sign_in_title), this, spec) }
        item {
            val browse = Intent(Intent.ACTION_VIEW, Uri.parse(link)).addCategory(Intent.CATEGORY_BROWSABLE)
            Button(
                onClick = { RemoteActivityHelper(this@MainActivity).startRemoteActivity(browse) },
                Modifier.fillMaxWidth().transformedHeight(this, spec),
                transformation = SurfaceTransformation(spec),
            ) {
                Text(stringResource(R.string.join_sign_in_on_phone))
            }
        }
    }

    private fun TransformingLazyColumnScope.devices(name: String, peers: List<Peer>, spec: TransformationSpec) {
        item { Header(stringResource(R.string.devices_this, name), this, spec) }
        if (peers.isEmpty()) item { Line(stringResource(R.string.devices_alone), Modifier.shrinking(this, spec)) }
        items(peers) { PeerRow(it, Modifier.shrinking(this, spec)) }
    }
}

// shrinking scales an item of plain text as it nears the screen's edge.
private fun Modifier.shrinking(item: TransformingLazyColumnItemScope, spec: TransformationSpec) =
    transformedHeight(item, spec).graphicsLayer {
        with(item) { with(spec) { applyContentTransformation(scrollProgress) } }
    }

@Composable
private fun Header(text: String, item: TransformingLazyColumnItemScope, spec: TransformationSpec) {
    ListHeader(Modifier.transformedHeight(item, spec), transformation = item.SurfaceTransformation(spec)) {
        Text(text, textAlign = TextAlign.Center)
    }
}

@Composable
private fun Joining(modifier: Modifier) {
    Row(modifier.fillMaxWidth(), Arrangement.spacedBy(8.dp, Alignment.CenterHorizontally), Alignment.CenterVertically) {
        CircularProgressIndicator(Modifier.size(20.dp))
        Text(stringResource(R.string.join_joining))
    }
}

@Composable
private fun Line(text: String, modifier: Modifier) {
    Text(text, modifier.fillMaxWidth(), color = MaterialTheme.colorScheme.onSurfaceVariant, textAlign = TextAlign.Center)
}

// PeerRow is another device, and whether it is online, read out as one.
@Composable
private fun PeerRow(peer: Peer, modifier: Modifier) {
    val status = stringResource(if (peer.online) R.string.peer_online else R.string.peer_offline)
    Column(modifier.fillMaxWidth().semantics(mergeDescendants = true) {}, horizontalAlignment = Alignment.CenterHorizontally) {
        Text(peer.name, style = MaterialTheme.typography.titleSmall)
        Text(status, style = MaterialTheme.typography.bodySmall, color = MaterialTheme.colorScheme.onSurfaceVariant)
    }
}
