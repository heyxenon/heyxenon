using System.Text.Json;
using Avalonia.Controls;

namespace Xenon;

// Closing the window hides it; xenon keeps running in the tray.
sealed partial class MainWindow : Window
{
    readonly Node node;
    Chat? chat;
    Control? chatView;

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

    public void FocusInput() => chat?.FocusInput();

    public void ShowShortcutProblem()
    {
        shortcutProblem.Text = GlobalShortcut.Problem;
        shortcutProblem.IsVisible = GlobalShortcut.Problem != null;
    }

    void OnChanged() => devices.Update(node);

    void OnChatted(string topic, JsonElement json) => chat?.OnEvent(topic, json);

    void OnStarted()
    {
        if (node.Xenon is not { } xenon)
        {
            return;
        }
        chat = new Chat(xenon);
        chatView = chat.View(() => ChangeModel(xenon));
        if (node.HasModel)
        {
            body.Content = chatView;
        }
        else
        {
            body.Content = new ModelPicker(xenon, node.Restart);
        }
    }

    void ChangeModel(Bind xenon) => body.Content = new ModelPicker(xenon, node.Restart, () => body.Content = chatView);
}
