using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace Xenon;

// MainWindow is xenon's window, a view of the node. Closing it hides it.
sealed class MainWindow : Window
{
    readonly Node node;
    readonly StackPanel status = new() { Spacing = 8, Margin = new Thickness(0, 0, 0, 16) };
    readonly ContentControl body = new();
    Chat? chat;

    public MainWindow(Node node)
    {
        this.node = node;
        Title = Words.AppName;
        Icon = new WindowIcon(typeof(MainWindow).Assembly.GetManifestResourceStream("app-icon-256.png")!);
        Width = 560;
        Height = 640;
        var page = new DockPanel { Margin = new Thickness(24) };
        DockPanel.SetDock(status, Dock.Top);
        page.Children.Add(status);
        page.Children.Add(body);
        Content = page;
        node.Started += OnStarted;
        node.Changed += Render;
        node.Chatted += OnChatted;
        OnStarted();
        Render();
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

    // A window closed for good, as from outside xenon, stops following the node.
    protected override void OnClosed(EventArgs e)
    {
        node.Started -= OnStarted;
        node.Changed -= Render;
        node.Chatted -= OnChatted;
        base.OnClosed(e);
    }

    void OnChatted(string topic, JsonElement json) => chat?.OnEvent(topic, json);

    void OnStarted()
    {
        if (node.Xenon is not { } xenon)
        {
            return;
        }
        chat = new Chat(xenon);
        void Pick() => body.Content = ModelPicker.View(xenon, node.Restart);
        if (node.HasModel)
        {
            body.Content = chat.View(Pick);
        }
        else
        {
            Pick();
        }
    }

    // FocusInput puts the keyboard focus in the chat's message box, when the chat is showing.
    public void FocusInput() => chat?.FocusInput();

    // Render shows the node's state above the chat, and why the xenon
    // shortcut doesn't work, when it doesn't.
    public void Render()
    {
        status.Children.Clear();
        if (node.Error != null)
        {
            status.Children.Add(new TextBlock { Text = Words.CouldntJoin(node.Error), Classes = { "fail" }, TextWrapping = TextWrapping.Wrap });
        }
        else if (node.Link != null)
        {
            var signIn = new Button { Content = Words.SignIn, Classes = { "accent" } };
            var url = new Uri(node.Link);
            signIn.Click += (_, _) => Launcher.LaunchUriAsync(url);
            status.Children.Add(signIn);
        }
        else if (node.Name == null)
        {
            status.Children.Add(new TextBlock { Text = Words.Joining, Classes = { "quiet" } });
        }
        else
        {
            status.Children.Add(new TextBlock { Text = Words.ThisIs(node.Name), Classes = { "title" } });
            foreach (var peer in node.Peers)
            {
                status.Children.Add(new TextBlock { Text = peer.Online ? Words.Online(peer.Name) : Words.Offline(peer.Name) });
            }
        }
        if (GlobalShortcut.Problem != null)
        {
            status.Children.Add(new TextBlock { Text = GlobalShortcut.Problem, TextWrapping = TextWrapping.Wrap });
        }
    }
}
