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

    // The chats.
    public const string Chats = "Chats";
    public const string NoChats = "No chats yet";
    public const string CouldntListChats = "Couldn't list the chats.";
    public const string NewChat = "New chat";
    public const string NewChatTip = "New chat (Ctrl+N)";
    public const string ChangeModel = "Change model";

    // A chat.
    public const string Chat = "Chat";
    public const string Messages = "Messages";
    public const string History = "History";
    public const string Empty = "What should xenon do?";
    public const string Opening = "Opening the chat";
    public const string Thought = "Thought it through";
    public static string UsedTools(int count) => count == 1 ? "Used 1 tool" : $"Used {count} tools";
    public const string Answering = "Answering";
    public static string YouSaid(string text) => $"You: {text}";
    public static string XenonSaid(string text) => $"xenon: {text}";
    public static string XenonStopped(string text) => $"xenon: {text} {Stopped}";
    public static string XenonUsed(string tool, string details) => details.Length > 0 ? $"xenon used {tool}: {details}" : $"xenon used {tool}";
    public static string WorkingFor(string doing, TimeSpan time) => $"{doing} · {(int)time.TotalMinutes}:{time.Seconds:00}";
    public const string Working = "Working on it";
    public static string WorkingOn(string device) => $"{device} is working on it";
    public const string Stopped = "Stopped.";
    public static string Away(string device) => $"{device} went offline while answering.";
    public const string Failed = "xenon couldn't finish that.";
    public const string CouldntOpen = "Couldn't open this chat.";
    public const string CouldntSend = "Couldn't send that. Your message is still here.";
    public const string CouldntStop = "Couldn't stop it.";
    public const string CouldntUnqueue = "Couldn't take that message back.";
    public const string CouldntContinue = "Couldn't continue.";
    public const string Continue = "Continue";
    public const string ContinueMessage = "Continue.";
    public const string Sending = "Sending…";
    public const string Waiting = "Waiting";
    public static string WaitingFrom(string device) => $"Waiting · from {device}";
    public const string DontSend = "Don't send";
    public static string DontSendThis(string message) => $"Don't send “{message}”";
    public const string AskHint = "Ask xenon…"; // in the empty box
    public const string Ask = "Ask xenon"; // the box's name
    public const string Send = "Send";
    public const string SendTip = "Send (Enter)";
    public const string Stop = "Stop";
    public const string StopTip = "Stop (Esc)";

    // The tray.
    public const string SignInToJoin = "Sign in to join your network";
    public const string JoinFailed = "Couldn't join your network";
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
        + "or run gsettings set org.gnome.desktop.interface toolkit-accessibility true. Then click Continue in xenon on this computer.";
    public const string AllowScreenAndInput = "xenon needs to see the screen and control the mouse and keyboard. "
        + "Allow it when the desktop asks, then click Continue in xenon on this computer.";
}
