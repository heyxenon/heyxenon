using System.Text.Json;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Xenon;

// One chat per launch. TODO: chat list, history, voice.
sealed class Chat(Bind xenon)
{
    sealed class Turn
    {
        public readonly TextBlock Thought = new() { Classes = { "quiet" }, TextWrapping = TextWrapping.Wrap };
        public readonly TextBlock Reply = new() { Classes = { "chat" }, TextWrapping = TextWrapping.Wrap };
        public readonly TextBlock Error = new() { Classes = { "fail" }, TextWrapping = TextWrapping.Wrap };
    }

    readonly string id = Guid.NewGuid().ToString();
    readonly StackPanel turns = new() { Spacing = 12 };
    readonly TextBox input = new() { PlaceholderText = Words.AskHint };
    readonly Button send = new() { Content = Words.Send, Classes = { "accent" } };
    Turn? running;

    public Control View(Action changeModel)
    {
        AutomationProperties.SetName(input, Words.Ask);
        send.Click += (_, _) => SendOrStop();
        input.KeyDown += (_, e) =>
        {
            if (e.Key == Avalonia.Input.Key.Enter)
            {
                SendOrStop();
            }
        };
        var change = new Button { Content = Words.ChangeModel };
        change.Click += (_, _) => changeModel();
        var row = new DockPanel { Margin = new(0, 8) };
        DockPanel.SetDock(send, Dock.Right);
        row.Children.Add(send);
        row.Children.Add(input);
        var view = new DockPanel();
        DockPanel.SetDock(change, Dock.Bottom);
        DockPanel.SetDock(row, Dock.Bottom);
        view.Children.Add(change);
        view.Children.Add(row);
        view.Children.Add(new ScrollViewer { Content = turns });
        return view;
    }

    public void FocusInput() => input.Focus();

    void SendOrStop()
    {
        if (running != null)
        {
            xenon.Call("stop", "{}");
            return;
        }
        var message = input.Text?.Trim();
        if (string.IsNullOrEmpty(message))
        {
            return;
        }
        input.Text = "";
        var turn = new Turn();
        turns.Children.Add(new StackPanel
        {
            Spacing = 4,
            Children = { new TextBlock { Text = message, Classes = { "chat" }, FontWeight = FontWeight.SemiBold, TextWrapping = TextWrapping.Wrap }, turn.Thought, turn.Reply, turn.Error },
        });
        try
        {
            xenon.Call("ask", JsonSerializer.Serialize(new { chat = id, text = message }));
            running = turn;
            send.Content = Words.Stop;
        }
        catch (InvalidOperationException e)
        {
            turn.Error.Text = e.Message;
        }
    }

    public void OnEvent(string topic, JsonElement body)
    {
        if (running == null)
        {
            return;
        }
        if (topic == "step")
        {
            foreach (var part in body.GetProperty("parts").EnumerateArray())
            {
                var text = part.TryGetProperty("text", out var t) ? t.GetString() : "";
                var shown = part.TryGetProperty("thought", out var th) && th.GetBoolean() ? running.Thought : running.Reply;
                shown.Text += text;
            }
            return;
        }
        running.Error.Text = body.TryGetProperty("error", out var error) ? error.GetString() : null;
        running = null;
        send.Content = Words.Send;
    }
}
