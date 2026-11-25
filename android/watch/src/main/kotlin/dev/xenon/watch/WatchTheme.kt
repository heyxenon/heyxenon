package dev.xenon.watch

import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color
import androidx.wear.compose.material3.ColorScheme
import androidx.wear.compose.material3.MaterialTheme

@Composable
fun WatchTheme(content: @Composable () -> Unit) {
    MaterialTheme(colorScheme = Colors, content = content)
}

private val Colors = ColorScheme(
    primary = Color(0xFF5B8CFF),
    onPrimary = Color(0xFF050507),
    background = Color.Black,
)
