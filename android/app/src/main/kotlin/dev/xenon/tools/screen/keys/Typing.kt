package dev.xenon.tools.screen.keys

import android.accessibilityservice.AccessibilityService
import android.content.ClipData
import android.content.ClipboardManager
import android.os.Build
import android.os.Bundle
import android.os.SystemClock
import android.view.accessibility.AccessibilityNodeInfo
import android.view.accessibility.AccessibilityNodeInfo.ACTION_ARGUMENT_SELECTION_END_INT
import android.view.accessibility.AccessibilityNodeInfo.ACTION_ARGUMENT_SELECTION_START_INT
import android.view.accessibility.AccessibilityNodeInfo.ACTION_ARGUMENT_SET_TEXT_CHARSEQUENCE
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat
import dev.xenon.devices.failure

// Typed says how text went into a field, and what the field holds after it.
data class Typed(val how: String, val holds: String?)

// typeInto puts text into a field at its cursor, or in place of all it holds
// when clear, by the first way the field takes: the keyboard's own connection
// (Android 13 on), setting its text, then pasting. With check, it reads the
// field back after each way and tries the next only while nothing changed, so
// the text never lands twice. It fails when no way worked.
fun AccessibilityService.typeInto(field: AccessibilityNodeInfo, text: String, clear: Boolean, check: Boolean = true): Typed {
    val before = field.held()
    val (start, end) = if (clear) 0 to before.length else field.selection(before)
    val whole = before.replaceRange(start, end, text)
    val ways = listOf<Pair<String, () -> Boolean>>(
        "typed through the keyboard" to { keyboardTypes(text, clear, start, end) },
        "set the field's text" to { field.trySetText(whole, start + text.length) },
        "pasted" to { pastes(field, text, start, end) },
    )
    for ((how, way) in ways) {
        if (!way()) continue
        if (!check || field.isPassword) return Typed(how, null)
        if (shows(field, text)) return Typed(how, field.held())
        // A way that changed the field but not as asked, as a field that formats
        // what it gets, is not tried again by another.
        if (field.held() != before) return Typed(how, field.held())
    }
    throw failure("tools.field_refused_text")
}

// shows waits a moment for the field to hold text, as an app takes the keyboard's text a little later.
private fun shows(field: AccessibilityNodeInfo, text: String): Boolean {
    val until = SystemClock.uptimeMillis() + CHECK_MS
    while (true) {
        field.refresh()
        if (field.held().contains(text)) return true
        if (SystemClock.uptimeMillis() >= until) return false
        Thread.sleep(CHECK_STEP_MS)
    }
}

private const val CHECK_MS = 600L
private const val CHECK_STEP_MS = 60L

// keyboardTypes types through the keyboard's own connection to the field,
// which reaches fields that refuse ACTION_SET_TEXT, as Compose's do. Android 13
// gives it to accessibility services.
private fun AccessibilityService.keyboardTypes(text: String, clear: Boolean, start: Int, end: Int): Boolean {
    if (Build.VERSION.SDK_INT < Build.VERSION_CODES.TIRAMISU) return false
    val connection = inputMethod?.takeIf { it.currentInputStarted }?.currentInputConnection ?: return false
    if (clear) connection.performContextMenuAction(android.R.id.selectAll) else connection.setSelection(start, end)
    connection.commitText(text, 1, null)
    return true
}

// pastes pastes through the clipboard, then puts back what the clipboard held
// when Android lets xenon read it.
private fun AccessibilityService.pastes(field: AccessibilityNodeInfo, text: String, start: Int, end: Int): Boolean {
    val clipboard = getSystemService(ClipboardManager::class.java)
    val kept = clipboard.primaryClip
    field.performAction(AccessibilityNodeInfo.ACTION_SET_SELECTION, selection(start, end))
    clipboard.setPrimaryClip(ClipData.newPlainText(text, text))
    val pasted = field.performAction(AccessibilityNodeInfo.ACTION_PASTE)
    if (kept != null) clipboard.setPrimaryClip(kept)
    return pasted
}

// held is the text the field holds. A password field only shows dots, and a
// hint isn't text, so neither counts.
fun AccessibilityNodeInfo.held(): String {
    if (isPassword || AccessibilityNodeInfoCompat.wrap(this).isShowingHintText) return ""
    return text?.toString().orEmpty()
}

// selection is the field's selection, or its end when it has none.
private fun AccessibilityNodeInfo.selection(held: String): Pair<Int, Int> {
    val a = textSelectionStart
    val b = textSelectionEnd
    if (a !in 0..held.length || b !in 0..held.length) return held.length to held.length
    return minOf(a, b) to maxOf(a, b)
}

// setText puts text in the field, with the cursor at its end as after typing.
fun AccessibilityNodeInfo.setText(text: String) {
    if (!trySetText(text, text.length)) throw failure("tools.field_refused_text")
}

private fun AccessibilityNodeInfo.trySetText(text: String, cursor: Int): Boolean {
    val set = performAction(AccessibilityNodeInfo.ACTION_SET_TEXT, Bundle().apply { putCharSequence(ACTION_ARGUMENT_SET_TEXT_CHARSEQUENCE, text) })
    if (set) performAction(AccessibilityNodeInfo.ACTION_SET_SELECTION, selection(cursor, cursor))
    return set
}

private fun selection(start: Int, end: Int) = Bundle().apply {
    putInt(ACTION_ARGUMENT_SELECTION_START_INT, start)
    putInt(ACTION_ARGUMENT_SELECTION_END_INT, end)
}
