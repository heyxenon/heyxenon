using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace Xenon;

record DeviceRow(string Name, bool Online, Geometry? Icon)
{
    public string Status => Online ? Words.Devices.StatusOnline : Words.Devices.StatusOffline;
    public string Spoken => $"{Name}, {Status}";
}

sealed partial class DevicesPage : UserControl
{
    readonly Node node;

    public DevicesPage(Node node)
    {
        InitializeComponent();
        this.node = node;
        openAtLogin.IsChecked = Startup.Enabled;
        Update();
    }

    public void Update()
    {
        thisDevice.Text = Words.Devices.This(node.Name ?? "");
        thisIcon.Data = Icon(Node.Kind, "");
        peers.ItemsSource = node.Peers.Select(peer => new DeviceRow(peer.Shown, peer.Online, Icon(peer.State?.Kind ?? "", peer.OS))).ToArray();
        noPeers.IsVisible = alone.IsVisible = node.Peers.Length == 0;
    }

    // Falls back to the device's system when it didn't say its kind.
    static Geometry? Icon(string kind, string os)
    {
        var key = kind switch
        {
            "phone" => "IconPhone",
            "tablet" => "IconTablet",
            "watch" => "IconWatch",
            "tv" => "IconTv",
            "laptop" => "IconLaptop",
            "desktop" => "IconDesktop",
            "server" => "IconServer",
            _ => os switch
            {
                "macOS" => "IconLaptop",
                "iOS" or "android" => "IconPhone",
                "windows" or "linux" => "IconDesktop",
                _ => "IconDevices",
            },
        };
        return Application.Current?.FindResource(key) as Geometry;
    }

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

    // The only device loses its chats for good, so the question says so.
    async void OnLeave(object? sender, RoutedEventArgs e)
    {
        var alone = node.Peers.Length == 0;
        var owner = (Window)TopLevel.GetTopLevel(this)!;
        if (await Confirm.Ask(owner, Words.Leave.Ask, alone ? Words.Leave.Alone : Words.Leave.Kept, Words.Common.Leave))
        {
            await Leave(owner, anyway: alone);
        }
    }

    // If the other devices couldn't copy the chats, it offers to leave anyway.
    async Task Leave(Window owner, bool anyway)
    {
        if (node.Xenon is not { } xenon)
        {
            return;
        }
        leave.IsEnabled = false;
        leaveText.Text = Words.Leave.Leaving;
        try
        {
            await Task.Run(() => xenon.Call<JsonElement>("leave", new { anyway }));
            node.Restart();
            return;
        }
        catch (InvalidOperationException failure)
        {
            leave.IsEnabled = true;
            leaveText.Text = Words.Leave.Network;
            if (await Confirm.Ask(owner, Words.Leave.Couldnt, Words.Leave.CouldntWhy(failure.Message), Words.Leave.Anyway))
            {
                await Leave(owner, anyway: true);
            }
        }
    }
}
