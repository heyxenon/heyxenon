using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Xenon;

// Closing the window hides it; xenon keeps running in the tray.
sealed partial class MainWindow : Window
{
    readonly Node node;
    ChatView? chat;
    bool listing; // set while the list is filled, so its selection isn't a pick
    Chat[] chats = [];

    public MainWindow(Node node)
    {
        InitializeComponent();
        Icon = new WindowIcon(typeof(MainWindow).Assembly.GetManifestResourceStream("app-icon-256.png")!);
        this.node = node;
        node.Started += OnStarted;
        node.Changed += OnChanged;
        node.Chatted += OnChatted;
        OnStarted();
        OnChanged();
        ShowShortcutProblem();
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

    // A window destroyed from outside xenon lets go of the node.
    protected override void OnClosed(EventArgs e)
    {
        node.Started -= OnStarted;
        node.Changed -= OnChanged;
        node.Chatted -= OnChatted;
        base.OnClosed(e);
    }

    public void FocusInput() => chat?.FocusBox();

    public void ShowShortcutProblem()
    {
        shortcutProblem.Text = GlobalShortcut.Problem;
        shortcutProblem.IsVisible = GlobalShortcut.Problem != null;
    }

    void OnChanged() => devices.Update(node);

    // Keeps the open chat across a new Bind, as after the model changes.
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
            ShowChat();
        }
        else
        {
            body.Content = new ModelPicker(xenon, node.Restart);
        }
    }

    void ShowChat()
    {
        body.Content = chat;
        Dispatcher.UIThread.Post(() => chat?.FocusBox(), DispatcherPriority.Loaded);
    }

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
        if (topic == "turn")
        {
            ShowChats();
        }
    }

    void List(Chat[] listed)
    {
        chats = listed;
        chat?.KeepTurns(chats);
        noChats.Text = Words.NoChats;
        noChats.IsVisible = chats.Length == 0;
        ShowChats();
    }

    void ShowChats()
    {
        chatList.ItemsSource = chats.Select(listed => new ChatRow(listed, chat?.IsAnswering(listed.Id) == true)).ToArray();
        PickOpenChat();
    }

    // A new chat appears in the list once its first message is stored, which
    // can be before or after send returns.
    void PickOpenChat()
    {
        listing = true;
        chatList.SelectedItem = (chatList.ItemsSource as ChatRow[])?.FirstOrDefault(row => row.Chat.Id == chat?.Id);
        listing = false;
    }

    void OnPicked(object? sender, SelectionChangedEventArgs e)
    {
        if (!listing && chatList.SelectedItem is ChatRow picked && chat != null)
        {
            chat.Open(picked.Chat.Id);
            body.Content = chat;
        }
    }

    void OnNewChat(object? sender, RoutedEventArgs e)
    {
        chatList.SelectedItem = null;
        chat?.Open(null);
        ShowChat();
    }

    void OnChangeModel(object? sender, RoutedEventArgs e)
    {
        if (node.Xenon is { } xenon)
        {
            body.Content = new ModelPicker(xenon, node.Restart, ShowChat);
        }
    }
}
