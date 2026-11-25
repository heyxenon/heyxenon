using System.Text.Json;

namespace Xenon;

// The shapes of Go's chat calls and events, which
// shared/libxenon/chats/README.md describes.

// Chat is a chat in the list; Turn is its last turn this device knows of.
record Chat(string Id, string Title, DateTimeOffset Updated, Turn? Turn)
{
    // Name is what the list shows: a chat that just started has no title yet.
    public string Name => Title.Length > 0 ? Title : Words.NewChat;
}

// Entry is one step of a chat: what the person said, or what xenon wrote,
// thought or called. Author is "user" or "xenon". Stopped marks what a reply
// had written when its turn was stopped.
record Entry(string Id, string Author, DateTimeOffset At, string Device, Part[] Parts, bool Stopped);

// Part is a piece of an entry or of a streaming step.
record Part(string? Text, bool Thought, ToolCall? FunctionCall);

record ToolCall(string Name, Dictionary<string, JsonElement>? Args);

// Queued is a message waiting for its chat's next turn.
record Queued(string Id, string Chat, string Text, string From, DateTimeOffset Arrived);

// Turn is a turn of a chat, which runs on Device. State is running, done,
// stopped, failed or away.
record Turn(string Chat, string Device, string State, string? Error)
{
    public bool Running => State == "running";
}

// Sent is where send put a message.
record Sent(string Chat, string Message);

// The bodies of the "history", "step" and "queue" events.
record HistoryNews(string Chat, Entry[] Entries, bool Whole);
record StepNews(string Chat, Part[] Parts);
record QueueNews(string Chat, Queued[] Queue);
