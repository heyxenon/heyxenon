namespace Xenon;

// Every word the app shows, so screens read alike; Go's messages come from Go,
// and "xenon" stays lower case even at the start of a sentence.
static class Words
{
    public const string AppName = "xenon";

    // The network.
    public const string SignIn = "Sign in";
    public const string Joining = "Joining…";
    public static string ThisIs(string device) => $"This is {device}";
    public static string CouldntJoin(string why) => $"Couldn't join: {why}.";
    public static string Online(string device) => $"{device} · online";
    public static string Offline(string device) => $"{device} · offline";

    // The model picker.
    public const string Provider = "Provider";
    public const string Model = "Model";
    public const string ApiKey = "API key";
    public const string Save = "Save";

    // The chat.
    public const string AskHint = "Ask xenon…"; // in the empty box
    public const string Ask = "Ask xenon"; // the box's name
    public const string Send = "Send";
    public const string Stop = "Stop";
    public const string ChangeModel = "Change model";

    // The tray.
    public const string Open = "Open xenon";
    public const string Quit = "Quit xenon";

    // When a tool lacks access.
    public const string NeedsAccess = "xenon needs access";
    public const string AccessibilityOff = "xenon can't read the screen until the desktop's accessibility is on: in GNOME, Settings > Accessibility, "
        + "or run gsettings set org.gnome.desktop.interface toolkit-accessibility true.";
    public const string AllowScreenAndInput = "xenon needs to see the screen and control the mouse and keyboard. Allow it when the desktop asks, then try again.";
}
