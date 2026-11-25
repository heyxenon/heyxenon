package dev.xenon.watch

import androidx.compose.runtime.Composable
import androidx.compose.ui.graphics.Color
import androidx.wear.compose.material3.ColorScheme
import androidx.wear.compose.material3.MaterialTheme

// WatchTheme is xenon's dark look from the phone's design/Theme.kt, on the
// black a watch face wants.
@Composable
fun WatchTheme(content: @Composable () -> Unit) {
    MaterialTheme(colorScheme = Colors, content = content)
}

private val Ink = Color(0xFFE8E9ED)
private val Quiet = Color(0xFFB6B7BA)
private val Canvas = Color(0xFF0E0F12)
private val Container = Color(0xFF1E1F23)
private val Raised = Color(0xFF2B2D33)
private val Link = Color(0xFF90B7FF)
private val Fail = Color(0xFFF3413C)

private val Colors = ColorScheme(
    primary = Ink,
    primaryDim = Quiet,
    primaryContainer = Raised,
    onPrimary = Canvas,
    onPrimaryContainer = Ink,
    secondary = Ink,
    secondaryDim = Quiet,
    secondaryContainer = Container,
    onSecondary = Canvas,
    onSecondaryContainer = Ink,
    tertiary = Link,
    tertiaryDim = Color(0xFF265BC4),
    tertiaryContainer = Color(0xFF1E3A6B),
    onTertiary = Color(0xFF131518),
    onTertiaryContainer = Color(0xFFDCE8FF),
    surfaceContainerLow = Color(0xFF17181C),
    surfaceContainer = Container,
    surfaceContainerHigh = Raised,
    onSurface = Ink,
    onSurfaceVariant = Quiet,
    outline = Color(0xFF76787D),
    outlineVariant = Color(0xFF2C2E33),
    background = Color.Black,
    onBackground = Ink,
    error = Fail,
    errorDim = Color(0xFFDD2729),
    errorContainer = Color(0xFF34120F),
    onError = Color(0xFF0F1216),
    onErrorContainer = Color(0xFFFFE2DE),
)
