package dev.xenon.chat

import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.lazy.rememberLazyListState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.selection.SelectionContainer
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Close
import androidx.compose.material.icons.filled.KeyboardArrowDown
import androidx.compose.material.icons.filled.KeyboardArrowUp
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.material3.minimumInteractiveComponentSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.res.pluralStringResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.LiveRegionMode
import androidx.compose.ui.semantics.Role
import androidx.compose.ui.semantics.liveRegion
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import dev.xenon.design.Mark
import dev.xenon.design.Space
import dev.xenon.shared.R

// Feed shows the open chat: its history, the reply streaming in, how its
// last turn ended, and the messages waiting for its next turn.
@Composable
fun Feed(chats: Chats, unqueue: (Queued) -> Unit, modifier: Modifier) {
    val feed = remember(chats.history, chats.steps) { feedItems(chats.history, chats.steps) }
    val turn = chats.turn
    // A stopped reply already says so under its text.
    val stoppedReplyLast = chats.history.lastOrNull()?.stopped == true
    val ended = turn?.let { ended(it, stoppedReplyLast) }
    val list = rememberLazyListState()
    // A keyed list holds on to the item in view, so new items would land
    // below it; follow them while the newest, or the Working line under it,
    // is in view.
    LaunchedEffect(feed.size, chats.queue.size, turn?.state) {
        if (list.firstVisibleItemIndex <= 1) list.animateScrollToItem(0)
    }
    // Laid out from the bottom up, so the newest stays in view as a reply grows.
    LazyColumn(
        modifier,
        state = list,
        contentPadding = PaddingValues(Space.l),
        reverseLayout = true,
        verticalArrangement = Arrangement.spacedBy(Space.m, Alignment.Bottom),
    ) {
        if (turn?.state == Turn.RUNNING) item { Working() }
        items(chats.queue.asReversed(), key = { it.id }) { Waiting(it, chats.isHere(it.from), unqueue) }
        if (ended != null) item { Ended(ended, failed = turn?.state == Turn.FAILED) }
        items(feed.asReversed(), key = { it.key }) { ShowItem(it) }
    }
}

// EmptyChat is what a new chat shows before anything is sent.
@Composable
fun EmptyChat(modifier: Modifier) {
    Column(
        modifier.padding(Space.xl),
        verticalArrangement = Arrangement.Center,
        horizontalAlignment = Alignment.CenterHorizontally,
    ) {
        Mark(64.dp)
        Text(
            stringResource(R.string.chat_empty),
            Modifier.padding(top = Space.l),
            style = MaterialTheme.typography.headlineSmall,
            textAlign = TextAlign.Center,
        )
    }
}

// OpenFailed says the open chat couldn't be read, with a way to try again.
@Composable
fun OpenFailed(why: String, retry: () -> Unit, modifier: Modifier) {
    Column(
        modifier.padding(Space.xl),
        verticalArrangement = Arrangement.spacedBy(Space.s, Alignment.CenterVertically),
        horizontalAlignment = Alignment.CenterHorizontally,
    ) {
        Text(stringResource(R.string.chat_open_failed), style = MaterialTheme.typography.titleMedium, textAlign = TextAlign.Center)
        Text(why, color = MaterialTheme.colorScheme.onSurfaceVariant, textAlign = TextAlign.Center)
        TextButton(onClick = retry) { Text(stringResource(R.string.try_again)) }
    }
}

// NothingYet is an open chat that holds nothing to show yet.
@Composable
fun NothingYet(modifier: Modifier) {
    Box(modifier.padding(Space.xl), contentAlignment = Alignment.Center) {
        Text(stringResource(R.string.chat_nothing_yet), color = MaterialTheme.colorScheme.onSurfaceVariant, textAlign = TextAlign.Center)
    }
}

// FeedItem is one thing the feed shows: something the person said, a reply,
// or the work xenon did between replies, its thinking and tool calls. key
// tells items apart, so an opened Work stays open as items come after it.
private sealed interface FeedItem {
    val key: String

    data class Said(override val key: String, val text: String) : FeedItem
    data class Reply(override val key: String, val text: String, val stopped: Boolean = false) : FeedItem
    data class Work(override val key: String, val parts: List<Part>) : FeedItem
}

private fun feedItems(history: List<Entry>, steps: List<Part>): List<FeedItem> {
    val items = mutableListOf<FeedItem>()
    for (entry in history) {
        entry.parts.forEachIndexed { i, part ->
            val key = "${entry.id}/$i"
            when {
                entry.author == Entry.XENON -> items.addPart(key, part)
                part is Part.Text -> items += FeedItem.Said(key, part.text)
            }
        }
        val last = items.lastOrNull()
        if (entry.stopped && last is FeedItem.Reply && last.key.startsWith("${entry.id}/")) {
            items[items.lastIndex] = last.copy(stopped = true)
        }
    }
    steps.forEachIndexed { i, part -> items.addPart("step/$i", part) }
    return items
}

// addPart adds a part of xenon's: text is a reply, and thinking and tool
// calls join the work right before them.
private fun MutableList<FeedItem>.addPart(key: String, part: Part) {
    val last = lastOrNull()
    when {
        part is Part.Text -> if (part.text.isNotBlank()) add(FeedItem.Reply(key, part.text.trim()))
        last is FeedItem.Work -> set(lastIndex, last.copy(parts = last.parts + part))
        else -> add(FeedItem.Work(key, listOf(part)))
    }
}

@Composable
private fun ShowItem(item: FeedItem) {
    when (item) {
        is FeedItem.Said -> Said(item.text)
        is FeedItem.Reply -> Reply(item.text, item.stopped)
        is FeedItem.Work -> Work(item.parts)
    }
}

// Reply is xenon's text, with "Stopped." under it when its turn was stopped
// partway.
@Composable
private fun Reply(text: String, stopped: Boolean) {
    Column(verticalArrangement = Arrangement.spacedBy(Space.xs)) {
        SelectionContainer { Text(text, style = MaterialTheme.typography.bodyLarge) }
        if (stopped) {
            Text(stringResource(R.string.chat_stopped), style = MaterialTheme.typography.labelMedium, color = MaterialTheme.colorScheme.onSurfaceVariant)
        }
    }
}

// Said is a message of the person's, in a bubble on the right.
@Composable
private fun Said(
    text: String,
    color: Color = MaterialTheme.colorScheme.tertiaryContainer,
    textColor: Color = MaterialTheme.colorScheme.onTertiaryContainer,
) {
    Box(Modifier.fillMaxWidth().padding(start = Space.xxl), contentAlignment = Alignment.CenterEnd) {
        Surface(color = color, contentColor = textColor, shape = Bubble) {
            Text(text, Modifier.padding(horizontal = Space.l, vertical = Space.m), style = MaterialTheme.typography.bodyLarge)
        }
    }
}

// Waiting is a message waiting for the chat's next turn, in a grey bubble,
// which the person can still stop from being sent. sentHere is false for one
// sent from another device, which the caption names.
@Composable
private fun Waiting(message: Queued, sentHere: Boolean, unqueue: (Queued) -> Unit) {
    val caption = if (sentHere) stringResource(R.string.chat_waiting) else stringResource(R.string.chat_waiting_from, message.from)
    Column(horizontalAlignment = Alignment.End) {
        Said(message.text, color = MaterialTheme.colorScheme.surfaceContainerHigh, textColor = MaterialTheme.colorScheme.onSurface)
        Row(verticalAlignment = Alignment.CenterVertically) {
            Text(caption, style = MaterialTheme.typography.labelMedium, color = MaterialTheme.colorScheme.onSurfaceVariant)
            IconButton(onClick = { unqueue(message) }) {
                Icon(Icons.Filled.Close, stringResource(R.string.chat_unqueue, message.text), Modifier.size(18.dp))
            }
        }
    }
}

// Work folds xenon's thinking and tool calls into one line that opens to
// show each step.
@Composable
private fun Work(parts: List<Part>) {
    var open by remember { mutableStateOf(false) }
    val quiet = MaterialTheme.colorScheme.onSurfaceVariant
    val tools = parts.count { it is Part.Call }
    val summary = if (tools == 0) stringResource(R.string.chat_thought) else pluralStringResource(R.plurals.chat_tools, tools, tools)
    val action = stringResource(if (open) R.string.chat_steps_hide else R.string.chat_steps_show)
    Column {
        Row(
            Modifier.minimumInteractiveComponentSize().clickable(onClickLabel = action, role = Role.Button) { open = !open },
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.spacedBy(Space.xs),
        ) {
            Text(summary, style = MaterialTheme.typography.bodyMedium, color = quiet)
            Icon(if (open) Icons.Filled.KeyboardArrowUp else Icons.Filled.KeyboardArrowDown, null, Modifier.size(18.dp), tint = quiet)
        }
        if (open) {
            for (part in parts) {
                Step(part)
            }
        }
    }
}

@Composable
private fun Step(part: Part) {
    // A tool's name, such as open_app, reads as "Open app".
    val text = when (part) {
        is Part.Call -> part.tool.replace('_', ' ').replaceFirstChar { it.uppercase() }
        is Part.Thought -> part.text.trim()
        is Part.Text -> part.text
    }
    Text(
        text,
        Modifier.padding(start = Space.l, bottom = Space.s),
        style = MaterialTheme.typography.bodyMedium,
        color = MaterialTheme.colorScheme.onSurfaceVariant,
    )
}

// Working shows that the chat's turn is answering.
@Composable
private fun Working() {
    Row(
        Modifier.semantics { liveRegion = LiveRegionMode.Polite },
        verticalAlignment = Alignment.CenterVertically,
        horizontalArrangement = Arrangement.spacedBy(Space.s),
    ) {
        CircularProgressIndicator(Modifier.size(16.dp), strokeWidth = 2.dp)
        Text(stringResource(R.string.chat_working), style = MaterialTheme.typography.bodyMedium, color = MaterialTheme.colorScheme.onSurfaceVariant)
    }
}

// ended says how the chat's last turn ended, or null if it simply answered,
// is still running, or stopped after a reply that says so itself.
@Composable
private fun ended(turn: Turn, stoppedReplyLast: Boolean): String? = when (turn.state) {
    Turn.FAILED -> stringResource(R.string.chat_failed, turn.error)
    Turn.STOPPED -> if (stoppedReplyLast) null else stringResource(R.string.chat_stopped)
    Turn.AWAY -> stringResource(R.string.chat_away, turn.device)
    else -> null
}

@Composable
private fun Ended(said: String, failed: Boolean) {
    val color = if (failed) MaterialTheme.colorScheme.error else MaterialTheme.colorScheme.onSurfaceVariant
    Text(said, Modifier.semantics { liveRegion = LiveRegionMode.Polite }, style = MaterialTheme.typography.bodyMedium, color = color)
}

private val Bubble = RoundedCornerShape(20.dp)
