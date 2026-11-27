using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;

namespace Xenon;

// One app for Windows and Linux; it keeps running in the tray after its window
// closes, until Quit.
static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (Instance.Knock())
        {
            return;
        }
        AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args, ShutdownMode.OnExplicitShutdown);
    }
}

sealed partial class App : Application
{
    readonly Node node = new();
    readonly NativeMenuItem status = new(); // what needs the person, at the top of the tray's menu
    MainWindow? window;

    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (!Directory.Exists(Node.Home))
            {
                Startup.Enable();
            }
            node.Start();
            desktop.Exit += (_, _) => node.Stop();
            ShowTray(desktop);
            _ = Instance.Listen(Open);
            _ = StartGlobalShortcut();
            if (desktop.Args?.Contains(Startup.Background) != true)
            {
                Open();
            }
        }
        base.OnFrameworkInitializationCompleted();
    }

    // Open brings xenon's window to the front, ready to type a message.
    void Open()
    {
        if (window == null)
        {
            window = new MainWindow(node);
            // Closing it only hides it, but a window closed from outside
            // xenon can't be shown again, so the next open makes a new one.
            window.Closed += (_, _) => window = null;
        }
        if (window.WindowState == WindowState.Minimized)
        {
            window.WindowState = WindowState.Normal;
        }
        window.Show();
        window.Activate();
        window.FocusInput();
    }

    // StartGlobalShortcut opens xenon each time the person presses the xenon
    // shortcut, from any app. Once xenon knows whether the keys reach it, the
    // window says why they don't, if they don't.
    async Task StartGlobalShortcut()
    {
        await GlobalShortcut.Start(() => Dispatcher.UIThread.Post(Open));
        window?.ShowShortcutProblem();
    }

    void ShowTray(IClassicDesktopStyleApplicationLifetime desktop)
    {
        var open = new NativeMenuItem(Words.Open);
        open.Click += (_, _) => Open();
        var quit = new NativeMenuItem(Words.Quit);
        quit.Click += (_, _) => desktop.Shutdown();
        status.Click += (_, _) => Open();
        var tray = new TrayIcon
        {
            Icon = new WindowIcon(typeof(App).Assembly.GetManifestResourceStream("tray-icon.png")!),
            Menu = [status, open, new NativeMenuItemSeparator(), quit],
        };
        tray.Clicked += (_, _) => Open();
        TrayIcon.SetIcons(this, [tray]);
        node.Changed += () => ShowStatus(tray);
        ShowStatus(tray);
    }

    // The tray shows only what needs the person, checked in the same order as
    // the window so the two agree.
    void ShowStatus(TrayIcon tray)
    {
        string? line = null;
        if (node.Error != null)
        {
            line = Words.JoinFailed;
        }
        else if (node.Link != null)
        {
            line = Words.SignInToJoin;
        }
        else if (node.Name == null)
        {
            line = Words.JoiningNetwork;
        }
        status.Header = line;
        status.IsVisible = line != null;
        tray.ToolTipText = line ?? Words.AppName;
    }
}
