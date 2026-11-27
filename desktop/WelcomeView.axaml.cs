using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Xenon;

sealed partial class WelcomeView : UserControl
{
    Node? node;
    Uri? link;

    public WelcomeView() => InitializeComponent();

    // Shows the most urgent part: an error, then a sign-in link, then joining.
    public void Update(Node shown)
    {
        node = shown;
        if (shown.Error != null)
        {
            why.Text = shown.Error;
            ShowOnly(failed);
        }
        else if (shown.Link != null)
        {
            // A new link is a new sign-in, so it hasn't been opened yet.
            if (link?.ToString() != shown.Link)
            {
                waiting.IsVisible = false;
                Dispatcher.UIThread.Post(() => signInButton.Focus(), DispatcherPriority.Loaded);
            }
            link = new Uri(shown.Link);
            ShowOnly(signIn);
        }
        else
        {
            ShowOnly(joining);
        }
    }

    void ShowOnly(Control part)
    {
        foreach (var child in parts.Children)
        {
            child.IsVisible = child == part;
        }
    }

    // Signing in happens in the browser, so the screen says it's waiting.
    void OnSignIn(object? sender, RoutedEventArgs e)
    {
        if (link != null)
        {
            _ = TopLevel.GetTopLevel(this)?.Launcher.LaunchUriAsync(link);
            waiting.IsVisible = true;
        }
    }

    void OnTryAgain(object? sender, RoutedEventArgs e) => node?.Restart();
}
