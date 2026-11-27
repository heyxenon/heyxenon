namespace Xenon;

// Every word the app shows, so screens read alike; Go's messages come from Go,
// and "xenon" stays lower case even at the start of a sentence.
static class Words
{
    public const string AppName = "xenon";

    // Joining the network.
    public const string Welcome = "Ask for what you want done. xenon does it on your computer, the way you would.";
    public const string SignInWhy = "Sign in on each of your devices to join them together, and ask xenon from any of them.";
    public const string SignIn = "Sign in";
    public const string WaitingForBrowser = "Waiting for the browser…";
    public const string JoiningNetwork = "Joining your network…";
    public const string JoinFailed = "Couldn't join your network";
    public const string TryAgain = "Try again";

    // The devices page.
    public const string Devices = "Devices";
    public static string ThisIs(string device) => $"This is {device}";
    public const string SeenByThisName = "Your other devices see it by this name.";
    public const string OpenAtLogin = "Open at login";
    public const string OpenAtLoginWhy = "So your other devices can reach this computer.";
    public const string OtherDevices = "Other devices";
    public const string NoOtherDevices = "No other devices yet";
    public const string SignInOthers = "Sign in to xenon on your other devices, and ask xenon from any of them.";
    public const string Online = "Online";
    public const string Offline = "Offline";
    public const string LeaveNetwork = "Leave the network";
    public const string LeaveKeepsNone = "This device signs out and keeps none of the chats.";
    public const string LeaveNetworkAsk = "Leave the network?";
    public const string LeaveOthersKeep = "Your other devices keep the chats.";
    public const string LeaveAlone = "This is your only device, so its chats are deleted for good.";
    public const string Leave = "Leave";
    public const string Leaving = "Leaving…";
    public const string CouldntLeave = "Couldn't leave";
    public static string LeaveAnywayWhy(string why) => $"{why}. If you leave anyway, what the other devices haven't copied is lost.";
    public const string LeaveAnyway = "Leave Anyway";

    // The permissions page.
    public const string Permissions = "Permissions";
    public const string ReadWindows = "Read what's in each window";
    public const string ReadWindowsWhy = "Apps opened before xenon may need reopening before it can read them.";
    public const string ClickAndType = "Click and type for you";
    public const string ClickAndTypeWhy = "Your computer will ask whether xenon may use the keyboard and mouse, and remembers your answer.";
    public const string On = "On";
    public const string TurnOn = "Turn on";
    public const string TurnOnReadWindows = "Turn on " + ReadWindows;
    public const string TurnOnClickAndType = "Turn on " + ClickAndType;
    public const string AsksWhenNeeded = "xenon also asks the first time a tool needs one.";

    // The model picker.
    public const string WhoAnswers = "Who answers";
    public const string CloudNote = "A cloud service gets what you ask, and what xenon reads to answer.";
    public const string Service = "Provider";
    public const string ChooseService = "Choose a provider";
    public const string Model = "Model";
    public const string ChooseModel = "Choose a model";
    public const string ApiKey = "API key";
    public const string PasteKey = "Paste the provider's key";
    public const string KeyKept = "xenon keeps it in this computer's credential store.";
    public static string CouldntListModels(string why) => $"Couldn't list the models: {why}.";
    public const string Cancel = "Cancel";
    public const string Save = "Save";

    // The chats.
    public const string Chats = "Chats";
    public const string NoChats = "No chats yet";
    public const string Delete = "Delete";
    public const string DeleteChatAsk = "Delete this chat?";
    public const string DeleteChatEverywhere = "It goes from all your devices.";
    public static string CouldntDelete(string why) => $"Couldn't delete the chat: {why}";
    public const string Rename = "Rename";
    public const string ChatName = "Chat name";
    public static string CouldntRename(string why) => $"Couldn't rename the chat: {why}";
    public const string CouldntListChats = "Couldn't list the chats.";
    public const string NewChat = "New chat";
    public const string NewChatTip = "New chat (Ctrl+N)";
    public const string ChangeModel = "Change model";

    // A chat.
    public const string Chat = "Chat";
    public const string Messages = "Messages";
    public const string History = "History";
    public const string Empty = "What should xenon do?";
    public const string OpeningChat = "Opening the chat";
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
    public static string StopChat(string title) => $"Stop “{title}”";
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
