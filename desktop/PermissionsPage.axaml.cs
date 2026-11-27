using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Xenon;

sealed partial class PermissionsPage : UserControl
{
    // The person may turn a permission on in the desktop's settings meanwhile.
    readonly DispatcherTimer recheck = new() { Interval = TimeSpan.FromSeconds(2) };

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
        recheck.Tick += async (_, _) => await Check();
        AttachedToVisualTree += async (_, _) =>
        {
            recheck.Start();
            await Check();
        };
        DetachedFromVisualTree += (_, _) => recheck.Stop();
    }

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

    static void Show(bool on, TextBlock onText, Button turnOn)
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
