using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Xenon;

// ChatView's other half: the box, and the calls that send, stop and take
// messages back.
sealed partial class ChatView
{
    (string? Chat, string Text, string Id)? unsent; // the last message that failed to send
    bool startingChat; // a new chat's first message is on its way

    // StartingChat holds back a second message for a new chat until the first
    // has started it; sent now, it would start a chat of its own.
    bool StartingChat => Id == null && startingChat;

    // OnKey sees keys before the box does: Enter sends from the box, Shift+Enter
    // starts a new line, and Esc stops the turn from anywhere in the chat.
    // Avalonia's Key is named in full, since the screen tools have a Key too.
    void OnKey(object? sender, KeyEventArgs e)
    {
        if (e.Key == Avalonia.Input.Key.Enter && e.Source == input && !e.KeyModifiers.HasFlag(KeyModifiers.Shift))
        {
            e.Handled = true;
            SendBox();
        }
        else if (e.Key == Avalonia.Input.Key.Escape && Running)
        {
            e.Handled = true;
            Stop();
        }
    }

    void OnSend(object? sender, RoutedEventArgs e) => SendBox();

    void OnStop(object? sender, RoutedEventArgs e) => Stop();

    // SendBox sends what the box holds, and puts it back if it couldn't.
    async void SendBox()
    {
        var text = input.Text?.Trim();
        if (string.IsNullOrEmpty(text) || StartingChat)
        {
            return;
        }
        var at = opened;
        input.Text = "";
        var why = await Send(text);
        if (why != null && at == opened)
        {
            trouble = (Words.CouldntSend, why);
            if (string.IsNullOrEmpty(input.Text))
            {
                input.Text = text;
            }
            Show();
        }
    }

    async void OnContinue(object? sender, RoutedEventArgs e)
    {
        var at = opened;
        var chat = continueIn;
        continueIn = null;
        Show();
        var why = await Send(Words.ContinueMessage);
        if (why != null && at == opened)
        {
            continueIn = chat;
            trouble = (Words.CouldntContinue, why);
            Show();
        }
    }

    // Send sends text to the open chat, or starts a chat with it, and says
    // why it failed, or null. It can take up to about 20 seconds while it
    // reaches the device that runs the chat, so the message shows as sending
    // until then.
    async Task<string?> Send(string text)
    {
        var to = Id;
        var at = opened;
        var message = MessageId(to, text);
        var pending = new Waiting(message, text, Words.Sending, CanTakeBack: false);
        sending.Add(pending);
        startingChat = to == null;
        trouble = null;
        ShowWaiting();
        Show();
        try
        {
            var sent = await Task.Run(() => xenon.Call<Sent>("send", new { chat = to ?? "", text, message }));
            unsent = null;
            if (to == null && at == opened)
            {
                await Adopt(sent.Chat);
            }
            return null;
        }
        catch (InvalidOperationException e)
        {
            unsent = (to, text, message);
            return e.Message;
        }
        finally
        {
            if (to == null)
            {
                startingChat = false;
            }
            sending.Remove(pending);
            ShowWaiting();
            Show();
        }
    }

    // MessageId makes a message's ID, or reuses the one of the same text that
    // just failed to reach the same chat, so Go won't answer it twice.
    string MessageId(string? chat, string text) =>
        unsent is { } failed && failed.Chat == chat && failed.Text == text ? failed.Id : Guid.NewGuid().ToString();

    // Adopt makes the chat that sending just started the open one. Its first
    // events came before its ID did, so it reads them.
    async Task Adopt(string chat)
    {
        Id = chat;
        ChatStarted?.Invoke();
        await Load(chat);
    }

    async void Stop()
    {
        if (Id is { } chat)
        {
            await CallInBackground(() => xenon.Call<JsonElement>("stop", new { chat }), Words.CouldntStop);
        }
    }

    async void OnUnqueue(object? sender, RoutedEventArgs e)
    {
        if ((sender as Control)?.DataContext is Waiting message && Id is { } chat)
        {
            await CallInBackground(() => xenon.Call<JsonElement>("unqueue", new { chat, message = message.Id }), Words.CouldntUnqueue);
        }
    }

    // CallInBackground makes a call off the UI thread, since it may have to
    // reach another device, and shows why it failed.
    async Task CallInBackground(Action call, string headline)
    {
        var at = opened;
        try
        {
            await Task.Run(call);
        }
        catch (InvalidOperationException e)
        {
            if (at == opened)
            {
                trouble = (headline, e.Message);
                Show();
            }
        }
    }
}
