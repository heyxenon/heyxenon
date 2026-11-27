using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Xenon;

sealed partial class PermissionsPage : UserControl
{
    readonly Action? onContinue;

    // With onContinue, the page is the first run's last step, which never
    // blocks: Continue is always there.
    public PermissionsPage(Action? onContinue = null)
    {
        InitializeComponent();
        this.onContinue = onContinue;
        if (onContinue != null)
        {
            title.Text = Words.Permissions.MayUseComputer;
            next.IsVisible = true;
        }
        openAtLogin.IsChecked = Startup.Enabled;
        AttachedToVisualTree += async (_, _) =>
        {
            if (TopLevel.GetTopLevel(this) is Window window)
            {
                window.Activated += OnActivated;
            }
            await Check();
        };
        DetachedFromVisualTree += (_, e) =>
        {
            if (e.RootVisual is Window window)
            {
                window.Activated -= OnActivated;
            }
        };
    }

    // The person may have turned a permission on in the desktop's settings
    // while xenon was in the back.
    async void OnActivated(object? sender, EventArgs e) => await Check();

    // OffCount counts the permissions not allowed yet, for the sidebar.
    public static async Task<int> OffCount() => (await Reading() ? 0 : 1) + (Input.AllowedNow ? 0 : 1);

    async Task Check()
    {
        Show(await Reading(), readingOn, turnOnReading);
        Show(Input.AllowedNow, inputOn, turnOnInput);
    }

    // A desktop with no accessibility service counts as off.
    static async Task<bool> Reading()
    {
        try
        {
            return await Desktop.Readable();
        }
        catch (Exception)
        {
            return false;
        }
    }

    static void Show(bool on, Control onText, Button turnOn)
    {
        onText.IsVisible = on;
        turnOn.IsVisible = !on;
    }

    async void OnTurnOnReading(object? sender, RoutedEventArgs e)
    {
        try
        {
            await Desktop.TurnOnReading();
        }
        catch (Exception)
        {
            // No accessibility service; the row stays off.
        }
        await Check();
    }

    // The desktop shows its own dialog the first time.
    async void OnTurnOnInput(object? sender, RoutedEventArgs e)
    {
        turnOnInput.IsEnabled = false;
        await Input.Allowed();
        turnOnInput.IsEnabled = true;
        await Check();
    }

    void OnContinue(object? sender, RoutedEventArgs e) => onContinue?.Invoke();

    void OnOpenAtLogin(object? sender, RoutedEventArgs e)
    {
        if (openAtLogin.IsChecked == true)
        {
            Startup.Enable();
        }
        else
        {
            Startup.Disable();
        }
    }
}
