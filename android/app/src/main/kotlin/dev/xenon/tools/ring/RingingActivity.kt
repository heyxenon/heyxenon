package dev.xenon.tools.ring

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.material3.Button
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.collectAsState
import androidx.compose.runtime.getValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.stringResource
import dev.xenon.design.Space
import dev.xenon.design.XenonTheme
import dev.xenon.shared.R

// RingingActivity is the ringing screen, shown over the lock screen until Ringer stops.
class RingingActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            val title by Ringer.title.collectAsState()
            LaunchedEffect(title) { if (title == null) finish() }
            XenonTheme {
                Surface(Modifier.fillMaxSize()) {
                    Column(
                        Modifier.fillMaxSize(),
                        verticalArrangement = Arrangement.spacedBy(Space.xl, Alignment.CenterVertically),
                        horizontalAlignment = Alignment.CenterHorizontally,
                    ) {
                        Text(title.orEmpty(), style = MaterialTheme.typography.headlineSmall)
                        Button(onClick = { Ringer.stop(this@RingingActivity) }) { Text(stringResource(R.string.stop)) }
                    }
                }
            }
        }
    }
}
