using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Xenon;

sealed partial class DevicesView : UserControl
{
    Uri? link;

    public DevicesView() => InitializeComponent();

    // Update shows the part that matters most: an error, then a sign-in
    // link, then joining while the device has no name yet, then joined.
    public void Update(Node node)
    {
        if (node.Error != null)
        {
            failed.Text = Words.CouldntJoin(node.Error);
            ShowOnly(failed);
        }
        else if (node.Link != null)
        {
            link = new Uri(node.Link);
            ShowOnly(signIn);
        }
        else if (node.Name == null)
        {
            ShowOnly(joining);
        }
        else
        {
            thisDevice.Text = Words.ThisIs(node.Name);
            ToolTip.SetTip(thisDevice, node.Name);
            peers.ItemsSource = node.Peers;
            alone.IsVisible = node.Peers.Length == 0;
            ShowOnly(joined);
        }
    }

    void ShowOnly(Control part)
    {
        foreach (var child in parts.Children)
        {
            child.IsVisible = child == part;
        }
    }

    void OnSignIn(object? sender, RoutedEventArgs e)
    {
        if (link != null)
        {
            _ = TopLevel.GetTopLevel(this)?.Launcher.LaunchUriAsync(link);
        }
    }
}
