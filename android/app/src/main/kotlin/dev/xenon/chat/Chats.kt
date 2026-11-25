package dev.xenon.chat

import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateMapOf
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import dev.xenon.access.Gate
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.withContext
import org.json.JSONArray
import org.json.JSONObject

// Chats is what the phone shows of the network's chats: the list, and the
// open chat's history, queue and turn. It follows Xenon's chat events on the
// main thread, and makes Xenon's chat calls off it, as some take seconds.
// shared/libxenon/chats/README.md describes the calls and events.
// gate tells whether a tool lacked access, and name is this device's name on
// the network, or null until it has joined.
class Chats(
    private val call: (name: String, args: String) -> String,
    private val gate: Gate,
    private val name: () -> String?,
) {
    var list by mutableStateOf(emptyList<Chat>())
        private set

    // listed is true once the list has been read.
    var listed by mutableStateOf(false)
        private set

    // open is the open chat's ID, or null for a new chat not sent yet.
    var open by mutableStateOf<String?>(null)
        private set

    var history by mutableStateOf(emptyList<Entry>())
        private set

    // queue is what waits for the open chat's next turn.
    var queue by mutableStateOf(emptyList<Queued>())
        private set

    // steps are the open chat's reply as it streams, until its entry is stored.
    var steps by mutableStateOf(emptyList<Part>())
        private set

    // opening is true while the open chat's history loads.
    var opening by mutableStateOf(false)
        private set

    // failed says why the open chat's history couldn't be read, or is null.
    var failed by mutableStateOf<String?>(null)
        private set

    // continueIn is the chat whose turn ran here while a tool lacked access:
    // once that turn ends, the chat offers Continue until it is sent.
    var continueIn by mutableStateOf<String?>(null)
        private set

    // Each chat's last turn, from the list and the turn events.
    private val turns = mutableStateMapOf<String, Turn>()

    // A call's answer can be older than an event that came while the call
    // ran. heard counts the events, and heardAt keeps the count when each
    // kind of news, such as "queue <chat>", last came, so an answer doesn't
    // undo newer news.
    private var heard = 0
    private val heardAt = mutableMapOf<String, Int>()

    // turn is the open chat's last turn, or null if none is known.
    val turn get() = open?.let { turns[it] }

    fun isRunning(chat: String) = turns[chat]?.state == Turn.RUNNING

    suspend fun refresh() {
        val since = heard
        val chats = JSONArray(xenon("chats", JSONObject()))
        if (!heardSince("chats", since)) takeList(chats, since)
    }

    // show opens chat, or a new chat when chat is null.
    suspend fun show(chat: String?) {
        if (chat != null && chat == open) return
        clear(chat)
        if (chat != null) load(chat)
    }

    // reload reads the open chat again, after it failed to open.
    suspend fun reload() {
        open?.let { load(it) }
    }

    // send sends text to the open chat, starting one if none is open.
    // message is the message's ID: sending again with the same one after a
    // failure doesn't get it answered twice.
    suspend fun send(text: String, message: String) {
        val from = open
        val args = JSONObject().put("chat", from.orEmpty()).put("text", text).put("message", message)
        val chat = JSONObject(xenon("send", args)).getString("chat")
        if (open != from) return // the person opened another chat meanwhile
        if (from == null) {
            open = chat
            // A new chat's first events may have come before open named it.
            // The message went either way; if this read fails, events bring the rest.
            runCatching { read(chat) }
        }
    }

    // continued notes that Continue was sent in continueIn.
    fun continued() {
        continueIn = null
    }

    suspend fun stop() {
        val chat = open ?: return
        xenon("stop", JSONObject().put("chat", chat))
    }

    suspend fun unqueue(message: Queued) {
        xenon("unqueue", JSONObject().put("chat", message.chat).put("message", message.id))
    }

    // onEvent takes the events whose topics are in TOPICS.
    fun onEvent(topic: String, body: String) {
        heard++
        when (topic) {
            // An event is the newest news, so nothing was heard since it.
            "chats" -> {
                heardAt["chats"] = heard
                takeList(JSONArray(body), since = heard)
            }
            "turn" -> takeTurn(Turn(JSONObject(body)))
            "queue" -> takeQueue(JSONObject(body))
            "history" -> takeHistory(JSONObject(body))
            "step" -> takeStep(JSONObject(body))
        }
    }

    // load reads chat while showing that it loads, and keeps why it failed.
    private suspend fun load(chat: String) {
        opening = true
        failed = null
        try {
            read(chat)
        } catch (e: CancellationException) {
            throw e
        } catch (e: Exception) {
            if (open == chat) failed = e.message.orEmpty()
        } finally {
            if (open == chat) opening = false
        }
    }

    // read reads what chat holds and what waits for it, keeping what events
    // brought while the calls ran.
    private suspend fun read(chat: String) {
        val since = heard
        val held = entries(JSONArray(xenon("history", JSONObject().put("chat", chat))))
        val waiting = queued(JSONArray(xenon("queue", JSONObject().put("chat", chat))))
        if (open != chat) return
        if (!heardSince("whole $chat", since)) history = joined(held, history)
        if (!heardSince("queue $chat", since)) queue = waiting
    }

    // takeList takes the list of chats, as known when the count of events
    // heard was since. A chat with no turn has none known any more, as after
    // a rejoin, when the turns the old Xenon ran ended untold.
    private fun takeList(chats: JSONArray, since: Int) {
        val before = list
        list = List(chats.length()) { Chat(chats.getJSONObject(it)) }
        listed = true
        // Another device deleted the open chat.
        if (before.any { it.id == open } && list.none { it.id == open }) clear(null)
        for (chat in list) {
            if (heardSince("turn ${chat.id}", since)) continue
            if (chat.turn != null) turns[chat.id] = chat.turn else turns.remove(chat.id)
        }
    }

    private fun takeTurn(turn: Turn) {
        heardAt["turn ${turn.chat}"] = heard
        turns[turn.chat] = turn
        if (turn.state == Turn.RUNNING) return
        if (turn.chat == open) steps = emptyList()
        // This device runs one turn at a time, so a tool that lacked access
        // here belongs to the turn that just ended here.
        if (isHere(turn.device) && gate.missing.isNotEmpty()) continueIn = turn.chat
    }

    // isHere says whether device is this one; "" is this one before it joined.
    fun isHere(device: String) = device == "" || device == name()

    private fun takeQueue(news: JSONObject) {
        val chat = news.getString("chat")
        heardAt["queue $chat"] = heard
        if (chat == open) queue = queued(news.getJSONArray("queue"))
    }

    private fun takeHistory(news: JSONObject) {
        val chat = news.getString("chat")
        val whole = news.optBoolean("whole")
        if (whole) heardAt["whole $chat"] = heard
        if (chat != open) return
        val entries = entries(news.getJSONArray("entries"))
        history = if (whole) entries else joined(history, entries)
        // xenon's stored entry holds what its steps showed.
        if (entries.any { it.author == Entry.XENON }) steps = emptyList()
    }

    // takeStep adds a piece of the reply as it is written, text to the text
    // before it and thoughts to the thoughts.
    private fun takeStep(news: JSONObject) {
        if (news.getString("chat") != open) return
        var shown = steps
        for (part in parts(news.getJSONArray("parts"))) {
            val last = shown.lastOrNull()
            shown = when {
                part is Part.Text && last is Part.Text -> shown.dropLast(1) + Part.Text(last.text + part.text)
                part is Part.Thought && last is Part.Thought -> shown.dropLast(1) + Part.Thought(last.text + part.text)
                else -> shown + part
            }
        }
        steps = shown
    }

    // clear opens chat with nothing shown yet.
    private fun clear(chat: String?) {
        open = chat
        history = emptyList()
        queue = emptyList()
        steps = emptyList()
        opening = false
        failed = null
    }

    private fun heardSince(news: String, since: Int) = (heardAt[news] ?: 0) > since

    private suspend fun xenon(name: String, args: JSONObject): String =
        withContext(Dispatchers.IO) { call(name, args.toString()) }

    companion object {
        val TOPICS = setOf("chats", "turn", "queue", "history", "step")
    }
}

// joined is shown plus the entries of more that shown lacks: an entry can
// come both in a history event and in the history just read.
private fun joined(shown: List<Entry>, more: List<Entry>): List<Entry> {
    val ids = shown.map { it.id }.toSet()
    return shown + more.filter { it.id !in ids }
}

class Chat(json: JSONObject) {
    val id: String = json.getString("id")
    val title: String = json.getString("title")
    val turn = json.optJSONObject("turn")?.let(::Turn)
}

class Turn(json: JSONObject) {
    val chat: String = json.getString("chat")
    val device: String = json.getString("device")
    val state: String = json.getString("state")
    val error: String = json.optString("error")

    companion object {
        const val RUNNING = "running"
        const val STOPPED = "stopped"
        const val FAILED = "failed"
        const val AWAY = "away"
    }
}

class Queued(json: JSONObject) {
    val id: String = json.getString("id")
    val chat: String = json.getString("chat")
    val text: String = json.getString("text")
    val from: String = json.getString("from") // the device it was sent from
}

class Entry(json: JSONObject) {
    val id: String = json.getString("id")
    val author: String = json.getString("author")
    val parts = parts(json.getJSONArray("parts"))

    // stopped marks xenon's entry that holds what a reply had written when
    // its turn was stopped.
    val stopped = json.optBoolean("stopped")

    companion object {
        const val XENON = "xenon"
    }
}

// Part is a piece of an entry or a step: something said or written, xenon's
// thinking, or a tool call.
sealed interface Part {
    data class Text(val text: String) : Part
    data class Thought(val text: String) : Part
    data class Call(val tool: String) : Part
}

private fun entries(list: JSONArray) = List(list.length()) { Entry(list.getJSONObject(it)) }

private fun queued(list: JSONArray) = List(list.length()) { Queued(list.getJSONObject(it)) }

private fun parts(list: JSONArray) = List(list.length()) { part(list.getJSONObject(it)) }

private fun part(json: JSONObject): Part {
    val call = json.optJSONObject("functionCall")
    return when {
        call != null -> Part.Call(call.getString("name"))
        json.optBoolean("thought") -> Part.Thought(json.optString("text"))
        else -> Part.Text(json.optString("text"))
    }
}
