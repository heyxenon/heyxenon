package dev.xenon

import android.os.Bundle
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material3.Surface
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Modifier
import dev.xenon.chat.ChatScreen
import dev.xenon.design.XenonTheme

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

    // Screen is the chat, or the model picker until a model is picked and
    // while the person changes it.
    @Composable
    private fun Screen(app: XenonApp) {
        var choosing by rememberSaveable { mutableStateOf(!app.hasModel) }
        if (choosing) {
            val back = if (app.hasModel) ({ choosing = false }) else null
            ModelScreen(app::call, back) { model ->
                app.useModel(model)
                choosing = false
            }
        } else {
            ChatScreen(app.chats, app.gate, app.network) { choosing = true }
        }
    }
}
