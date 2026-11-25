namespace Xenon;

// Every word the app shows, so screens read alike; Go's messages come from Go,
// and "xenon" stays lower case even at the start of a sentence.
static class Words
{
    public const string AppName = "xenon";

    // The network.
    public const string Devices = "Devices";
    public const string OtherDevices = "Your other devices";
    public const string JoinNetwork = "Join your network";
    public const string SignInWhy = "Sign in so your other devices can reach this computer.";
    public const string SignIn = "Sign in";
    public const string Joining = "Joining…";
    public static string CouldntJoin(string why) => $"Couldn't join: {why}.";
    public static string ThisIs(string device) => $"This is {device}";
    public const string Alone = "Just this computer so far. Add your phone or another computer, and ask xenon from any of them.";
    public const string Online = "online";
    public const string Offline = "offline";

    // The model picker.
    public const string WhoAnswers = "Who answers";
    public const string CloudNote = "xenon thinks with a cloud service. The service gets what you ask, and what xenon reads to answer.";
    public const string Service = "Service";
    public const string ChooseService = "Choose a service";
    public const string Model = "Model";
    public const string ChooseModel = "Choose a model";
    public const string ApiKey = "API key";
    public const string PasteKey = "Paste the service's key";
    public const string KeyKept = "Kept in this computer's credential store.";
    public static string CouldntListModels(string why) => $"Couldn't list the models: {why}.";
    public const string Cancel = "Cancel";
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

    // Why the xenon shortcut doesn't work.
    public const string ShortcutTaken = "Another app already uses Alt+Shift+Space, so the xenon shortcut doesn't work.";
    public const string ShortcutNotAllowed = "The desktop didn't allow the xenon shortcut.";
    public const string ShortcutUnsupported = "This desktop doesn't let apps have a shortcut of their own. "
        + "To open xenon from anywhere, add a shortcut that runs xenon in the desktop's keyboard settings.";

    // When a tool lacks access.
    public const string NeedsAccess = "xenon needs access";
    public const string AccessibilityOff = "xenon can't read the screen until the desktop's accessibility is on: in GNOME, Settings > Accessibility, "
        + "or run gsettings set org.gnome.desktop.interface toolkit-accessibility true.";
    public const string AllowScreenAndInput = "xenon needs to see the screen and control the mouse and keyboard. Allow it when the desktop asks, then try again.";
}
