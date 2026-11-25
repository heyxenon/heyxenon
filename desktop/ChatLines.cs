using System.Text.Json;

namespace Xenon;

// Line is one line of a chat as the window shows it; ChatView.axaml gives
// each kind its look. Spoken is what a screen reader says for it, so it can
// tell who said what.
abstract record Line;

// Said is what the person said.
record Said(string Text) : Line
{
    public string Spoken => Words.YouSaid(Text);
}

// Wrote is what xenon wrote back; Stopped marks the end of a reply that was
// stopped part way.
record Wrote(string Text, bool Stopped = false) : Line
{
    public string Spoken => Stopped ? Words.XenonStopped(Text) : Words.XenonSaid(Text);
}

// Thought is xenon's thinking, folded away.
record Thought(string Text) : Line;

// Ran is a tool xenon used, with the plain values it was given.
record Ran(string Tool, string Details) : Line
{
    public string Spoken => Words.XenonUsed(Tool, Details);
}

// Waiting is a message in the queue, or one still being sent, which can't
// be taken back yet.
record Waiting(string Id, string Text, string Caption, bool CanTakeBack)
{
    // TakeBackName names the "Don't send" button after its message.
    public string TakeBackName => Words.DontSendThis(Text);
}

static class Lines
{
    // Of turns an entry into the lines that show it.
    public static IEnumerable<Line> Of(Entry entry)
    {
        var lastText = Array.FindLastIndex(entry.Parts, part => !string.IsNullOrEmpty(part.Text));
        for (var i = 0; i < entry.Parts.Length; i++)
        {
            var part = entry.Parts[i];
            if (part.FunctionCall is { } call)
            {
                yield return new Ran(call.Name, Details(call));
            }
            else if (string.IsNullOrEmpty(part.Text))
            {
                continue;
            }
            else if (entry.Author == "user")
            {
                yield return new Said(part.Text);
            }
            else if (part.Thought)
            {
                yield return new Thought(part.Text);
            }
            else
            {
                yield return new Wrote(part.Text, Stopped: entry.Stopped && i == lastText);
            }
        }
    }

    // Details lists a call's text and number arguments, e.g. "pixel, open_app".
    static string Details(ToolCall call)
    {
        var plain = (call.Args ?? []).Values
            .Where(value => value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
            .Select(value => value.ToString());
        return string.Join(", ", plain);
    }
}
