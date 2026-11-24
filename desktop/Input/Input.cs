using System.Diagnostics;
using SharpHook.Data;
using SharpHook.Simulation;

namespace Xenon;

// Input drives the mouse and keyboard through SharpHook, the same on both
// OSes. On Linux it uses X11's XTest; on Wayland it needs write access to
// /dev/uinput and has no absolute pointer positions.
static class Input
{
    static readonly EventSimulator simulator = EventSimulator.Create("xenon");

    // A scroll turns the wheel five notches, as old xenon did. One notch is 120.
    const short scrollTurn = 5 * 120;

    public static void Click((int X, int Y) at)
    {
        var result = simulator.Sequence()
            .AddMouseMovement((short)at.X, (short)at.Y)
            .AddMousePress(MouseButton.Button1)
            .AddMouseRelease(MouseButton.Button1)
            .Simulate();
        Check(result);
    }

    // Press presses a button at a point and holds it for hold, which is a long press.
    public static async Task Press((int X, int Y) at, TimeSpan hold, bool right)
    {
        var button = MouseButton.Button1;
        if (right)
        {
            button = MouseButton.Button2;
        }
        var down = simulator.Sequence()
            .AddMouseMovement((short)at.X, (short)at.Y)
            .AddMousePress(button)
            .Simulate();
        Check(down);
        await Task.Delay(hold);
        Check(simulator.SimulateMouseRelease(button));
    }

    // Scroll turns the wheel at a point: up shows what is above, as the wheel does.
    public static void Scroll((int X, int Y) at, string direction)
    {
        // SharpHook turns the wheel up or left for a positive rotation.
        var (rotation, axis) = direction switch
        {
            "up" => (scrollTurn, MouseWheelScrollDirection.Vertical),
            "down" => (-scrollTurn, MouseWheelScrollDirection.Vertical),
            "left" => (scrollTurn, MouseWheelScrollDirection.Horizontal),
            "right" => (-scrollTurn, MouseWheelScrollDirection.Horizontal),
            _ => throw new UnreachableException(),
        };
        var result = simulator.Sequence()
            .AddMouseMovement((short)at.X, (short)at.Y)
            .AddMouseWheel((short)rotation, axis)
            .Simulate();
        Check(result);
    }

    static void Check(UioHookResult result)
    {
        if (result != UioHookResult.Success)
        {
            throw new InvalidOperationException($"The input didn't reach the app ({result}).");
        }
    }
}
