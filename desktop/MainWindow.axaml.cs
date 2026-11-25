using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Xenon;

// MainWindow is xenon's window, a view of the node. Closing it hides it.
sealed partial class MainWindow : Window
{
    readonly Node node;
    ChatView? chat;
    bool listing; // set while the list is filled, so its selection isn't a pick

    public MainWindow(Node node)
    {
        InitializeComponent();
        this.node = node;
        node.Started += OnStarted;
        node.Changed += () => devices.Update(node);
        node.Chatted += OnChatted;
        OnStarted();
        devices.Update(node);
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (e.CloseReason == WindowCloseReason.WindowClosing)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnClosing(e);
    }

    // OnStarted makes a chat view for the node's new Bind, keeping the chat
    // that was open, as after the model changes.
    void OnStarted()
    {
        if (node.Xenon is not { } xenon)
        {
            return;
        }
        var open = chat?.Id;
        chat = new ChatView(xenon, node);
        chat.ChatStarted += PickOpenChat;
        _ = ListChats(xenon);
        chat.Open(open);
        PickOpenChat();
        if (node.HasModel)
        {
            body.Content = chat;
        }
        else
        {
            body.Content = new ModelPicker(xenon, node.Restart);
        }
    }

    // ListChats asks Go for the chats off the UI thread, then lists them.
    async Task ListChats(Bind xenon)
    {
        try
        {
            List(await Task.Run(() => xenon.Call<Chat[]>("chats", new { })));
        }
        catch (InvalidOperationException)
        {
            noChats.Text = Words.CouldntListChats;
            noChats.IsVisible = true;
        }
    }

    void OnChatted(string topic, JsonElement body)
    {
        if (topic == "chats")
        {
            List(body.Deserialize<Chat[]>(GoJson.Options)!);
            return;
        }
        chat?.OnEvent(topic, body);
    }

    // List fills the list of chats, keeping the open one picked.
    void List(Chat[] chats)
    {
        chatList.ItemsSource = chats;
        PickOpenChat();
        noChats.Text = Words.NoChats;
        noChats.IsVisible = chats.Length == 0;
        chat?.KeepTurns(chats);
    }

    // PickOpenChat marks the open chat in the list. A new chat joins the list
    // once its first message is stored, which may come before or after sending
    // it has answered.
    void PickOpenChat()
    {
        listing = true;
        chatList.SelectedItem = (chatList.ItemsSource as Chat[])?.FirstOrDefault(listed => listed.Id == chat?.Id);
        listing = false;
    }

    void OnPicked(object? sender, SelectionChangedEventArgs e)
    {
        if (!listing && chatList.SelectedItem is Chat picked && chat != null)
        {
            chat.Open(picked.Id);
            body.Content = chat;
        }
    }

    void OnNewChat(object? sender, RoutedEventArgs e)
    {
        chatList.SelectedItem = null;
        chat?.Open(null);
        body.Content = chat;
        chat?.FocusBox();
    }

    // OnChangeModel shows the model picker, which can go back to the chat.
    void OnChangeModel(object? sender, RoutedEventArgs e)
    {
        if (node.Xenon is { } xenon)
        {
            body.Content = new ModelPicker(xenon, node.Restart, () => body.Content = chat);
        }
    }
}
