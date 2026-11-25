package dev.xenon

import android.content.Intent
import android.net.Uri
import android.os.Bundle
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.material3.Button
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.stringResource
import dev.xenon.design.Space
import dev.xenon.design.XenonTheme
import dev.xenon.shared.R

class MainActivity : DeviceActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        val app = application as XenonApp
        setContent {
            XenonTheme {
                Surface(Modifier.fillMaxSize()) { Screen(app) }
            }
        }
    }

    @Composable
    private fun Screen(app: XenonApp) {
        val (error, link, name, peers) = app.network
        var choosing by remember { mutableStateOf(!app.hasModel) }
        Column(Modifier.safeDrawingPadding().padding(Space.xl), verticalArrangement = Arrangement.spacedBy(Space.s)) {
            when {
                error != null -> Text(stringResource(R.string.join_failed, error))
                link != null -> Button(onClick = { startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(link))) }) {
                    Text(stringResource(R.string.join_sign_in))
                }
                name == null -> Text(stringResource(R.string.join_joining))
                else -> {
                    Text(stringResource(R.string.devices_this, name), style = MaterialTheme.typography.titleLarge)
                    for (peer in peers) {
                        Text(stringResource(if (peer.online) R.string.devices_online else R.string.devices_offline, peer.name))
                    }
                }
            }
            if (choosing) {
                ModelPicker(app::call) { provider, model, key ->
                    app.useModel(Model(provider, model, key))
                    choosing = false
                }
            } else {
                ChatScreen(app.chat, app.gate, Modifier.weight(1f)) { choosing = true }
            }
        }
    }
}
