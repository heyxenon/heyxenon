using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Xenon;

// One app for Windows and Linux; its theme is in App.axaml. It keeps running
// in the tray after its window closes, until Quit.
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

// App starts the node, the tray icon and the window.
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
            if (desktop.Args?.Contains(Startup.Background) != true)
            {
                Open();
            }
        }
        base.OnFrameworkInitializationCompleted();
    }

    void Open()
    {
        window ??= new MainWindow(node);
        window.Show();
        window.Activate();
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
            Icon = new WindowIcon(typeof(App).Assembly.GetManifestResourceStream("icon.png")!),
            Menu = [status, open, new NativeMenuItemSeparator(), quit],
        };
        tray.Clicked += (_, _) => Open();
        TrayIcon.SetIcons(this, [tray]);
        node.Changed += () => ShowStatus(tray);
        ShowStatus(tray);
    }

    // ShowStatus puts what needs the person, if anything, at the top of the
    // tray's menu and in its tooltip; the window has the rest. It checks in
    // the same order as DevicesView.Update.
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
            line = Words.Joining;
        }
        status.Header = line;
        status.IsVisible = line != null;
        tray.ToolTipText = line ?? Words.AppName;
    }
}
