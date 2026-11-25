using Avalonia.Controls;

namespace Xenon;

// MainWindow is xenon's window, a view of the node. Closing it hides it.
sealed partial class MainWindow : Window
{
    readonly Node node;
    Chat? chat;
    Control? chatView;

    public MainWindow(Node node)
    {
        InitializeComponent();
        this.node = node;
        node.Started += OnStarted;
        node.Changed += () => devices.Update(node);
        node.Chatted += (topic, json) => chat?.OnEvent(topic, json);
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

    // ChangeModel shows the model picker, which can go back to the chat.
    void ChangeModel(Bind xenon) => body.Content = new ModelPicker(xenon, node.Restart, () => body.Content = chatView);
}
