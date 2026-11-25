using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Xenon;

// One app for Windows and Linux, with the UI built in code and its theme in
// App.axaml. It keeps running in the tray after its window closes, until Quit.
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
        var tray = new TrayIcon
        {
            Icon = new WindowIcon(typeof(App).Assembly.GetManifestResourceStream("icon.png")!),
            ToolTipText = Words.AppName,
            Menu = [open, quit],
        };
        tray.Clicked += (_, _) => Open();
        TrayIcon.SetIcons(this, [tray]);
    }
}
