using System.Text.Json;

namespace Xenon;

// Each kind's Spoken is what a screen reader says, so it names who said what.
abstract record Line;

record Said(string Text) : Line
{
    public string Spoken => Words.YouSaid(Text);
}

// Stopped marks a reply cut short by Stop.
record Wrote(string Text, bool Stopped = false) : Line
{
    public string Spoken => Stopped ? Words.XenonStopped(MarkdownView.Plain(Text)) : Words.XenonSaid(MarkdownView.Plain(Text));
}

record Thought(string Text) : Line;

record Ran(string Tool, string Details) : Line
{
    public string Spoken => Words.XenonUsed(Tool, Details);
}

// A queued message, or one still being sent, which can't be taken back yet.
record Waiting(string Id, string Text, string Caption, bool CanTakeBack)
{
    // Names the "Don't send" button after its message, for screen readers.
    public string TakeBackName => Words.DontSendThis(Text);
}

static class Lines
{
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

    // Only text and number arguments, as in "pixel, open_app".
    static string Details(ToolCall call)
    {
        var plain = (call.Args ?? []).Values
            .Where(value => value.ValueKind is JsonValueKind.String or JsonValueKind.Number)
            .Select(value => value.ToString());
        return string.Join(", ", plain);
    }
}
