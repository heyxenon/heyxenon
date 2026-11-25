package dev.xenon.chat

import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Add
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.FilledTonalButton
import androidx.compose.material3.HorizontalDivider
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.ModalDrawerSheet
import androidx.compose.material3.NavigationDrawerItem
import androidx.compose.material3.Text
import androidx.compose.material3.TextButton
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.contentDescription
import androidx.compose.ui.semantics.heading
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import dev.xenon.DeviceList
import dev.xenon.Network
import dev.xenon.design.Mark
import dev.xenon.design.Space
import dev.xenon.shared.R

// ChatDrawer lists the chats, the one updated last first, and below them
// the network's devices and the way to change the model.
@Composable
fun ChatDrawer(chats: Chats, network: Network, openChat: (String?) -> Unit, changeModel: () -> Unit) {
    ModalDrawerSheet {
        Column(Modifier.padding(horizontal = Space.m)) {
            Row(Modifier.padding(Space.l), verticalAlignment = Alignment.CenterVertically, horizontalArrangement = Arrangement.spacedBy(Space.s)) {
                Mark(24.dp)
                Text(stringResource(R.string.app_name), style = MaterialTheme.typography.titleLarge)
            }
            FilledTonalButton(onClick = { openChat(null) }, Modifier.fillMaxWidth()) {
                Icon(Icons.Filled.Add, null, Modifier.size(18.dp))
                Text(stringResource(R.string.chat_new), Modifier.padding(start = Space.s))
            }
            Text(
                stringResource(R.string.chat_list),
                Modifier.padding(start = Space.l, top = Space.l, bottom = Space.xs).semantics { heading() },
                style = MaterialTheme.typography.labelLarge,
                color = MaterialTheme.colorScheme.onSurfaceVariant,
            )
            LazyColumn(Modifier.weight(1f)) {
                items(chats.list, key = { it.id }) { chat ->
                    ChatRow(chat, chat.id == chats.open, chats.isRunning(chat.id)) { openChat(chat.id) }
                }
                if (chats.listed && chats.list.isEmpty()) {
                    item { Text(stringResource(R.string.chat_none), Modifier.padding(Space.l), color = MaterialTheme.colorScheme.onSurfaceVariant) }
                }
            }
            HorizontalDivider()
            Column(Modifier.padding(Space.l)) {
                network.name?.let { DeviceList(it, network.peers) }
                TextButton(onClick = changeModel, Modifier.padding(top = Space.s)) {
                    Text(stringResource(R.string.model_change))
                }
            }
        }
    }
}

// ChatRow is one chat in the list, with a spinner while a turn of it runs.
@Composable
private fun ChatRow(chat: Chat, open: Boolean, running: Boolean, onClick: () -> Unit) {
    val working = stringResource(R.string.chat_working)
    NavigationDrawerItem(
        label = { Text(chat.title.ifEmpty { stringResource(R.string.chat_new) }, maxLines = 1, overflow = TextOverflow.Ellipsis) },
        selected = open,
        onClick = onClick,
        badge = {
            if (running) {
                CircularProgressIndicator(Modifier.size(16.dp).semantics { contentDescription = working }, strokeWidth = 2.dp)
            }
        },
    )
}
