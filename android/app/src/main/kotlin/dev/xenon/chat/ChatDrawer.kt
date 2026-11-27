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
import androidx.compose.material.icons.outlined.Assistant
import androidx.compose.material.icons.outlined.Devices
import androidx.compose.material.icons.outlined.Memory
import androidx.compose.material.icons.outlined.PanTool
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.FilledTonalButton
import androidx.compose.material3.Icon
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.ModalDrawerSheet
import androidx.compose.material3.NavigationDrawerItem
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.graphics.vector.ImageVector
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.semantics.contentDescription
import androidx.compose.ui.semantics.heading
import androidx.compose.ui.semantics.semantics
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import dev.xenon.Page
import dev.xenon.design.Mark
import dev.xenon.design.Space
import dev.xenon.shared.R

@Composable
fun ChatDrawer(chats: Chats, openChat: (String?) -> Unit, chooseAssistant: (() -> Unit)?, open: (Page) -> Unit) {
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
            PageItem(Icons.Outlined.Devices, stringResource(R.string.devices_title)) { open(Page.Devices) }
            PageItem(Icons.Outlined.Memory, stringResource(R.string.model_model)) { open(Page.Model) }
            PageItem(Icons.Outlined.PanTool, stringResource(R.string.permissions_title)) { open(Page.Permissions) }
            if (chooseAssistant != null) PageItem(Icons.Outlined.Assistant, stringResource(R.string.assistant_choose), chooseAssistant)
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
        }
    }
}

@Composable
private fun PageItem(icon: ImageVector, title: String, onClick: () -> Unit) {
    NavigationDrawerItem(
        label = { Text(title) },
        selected = false,
        onClick = onClick,
        icon = { Icon(icon, null) },
    )
}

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
