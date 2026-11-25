using System.Collections.ObjectModel;
using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace Xenon;

// ChatView shows one chat at a time, kept up to date by Go's chat events.
// The calls and events it uses are in shared/libxenon/chats/README.md.
sealed partial class ChatView : UserControl
{
    // How long a chat may take to open before the window says it's loading.
    static readonly TimeSpan slowToOpen = TimeSpan.FromMilliseconds(300);

    readonly Bind xenon;
    readonly Node node;
    readonly Dictionary<string, Turn> turns = []; // each chat's last turn

    // The open chat.
    readonly List<Entry> entries = []; // oldest first
    readonly ObservableCollection<Line> lines = [];
    Queued[] queued = [];
    readonly List<Waiting> sending = []; // until the queue or send's answer has them
    bool loading;
    (string Headline, string Why)? trouble; // why a call failed, until the next one
    string? continueIn; // the chat whose turn lacked access, until Continue is sent

    // opened counts the chats opened, so an answer that comes after the
    // person moved on is dropped. queueNews and wholeNews count the queue
    // events and whole histories, so a slower read doesn't undo them.
    int opened, queueNews, wholeNews;

    public ChatView(Bind xenon, Node node)
    {
        InitializeComponent();
        this.xenon = xenon;
        this.node = node;
        history.ItemsSource = lines;
        // Before the box takes Enter as a new line.
        AddHandler(KeyDownEvent, OnKey, RoutingStrategies.Tunnel);
        input.TextChanged += (_, _) => Show();
        Show();
    }

    // Id is the open chat's, or null for a new chat that has no ID yet.
    public string? Id { get; private set; }

    // ChatStarted is raised when sending starts a new chat.
    public event Action? ChatStarted;

    // Running says whether the open chat's turn is answering, on any device.
    bool Running => Id != null && turns.GetValueOrDefault(Id)?.Running == true;

    // KeepTurns takes each chat's last turn from the list of chats, for a
    // chat whose turn began before this view heard of it.
    public void KeepTurns(IEnumerable<Chat> chats)
    {
        foreach (var chat in chats)
        {
            if (chat.Turn is { } turn)
            {
                turns[chat.Id] = turn;
            }
        }
        Show();
    }

    // Open shows a chat, or a new one when id is null.
    public void Open(string? id)
    {
        if (id != null && id == Id)
        {
            return;
        }
        opened++;
        Id = id;
        entries.Clear();
        lines.Clear();
        sending.Clear();
        ShowQueue([]);
        DropSteps();
        loading = false;
        trouble = null;
        Show();
        if (id != null)
        {
            _ = Load(id);
        }
    }

    public void FocusBox() => input.Focus();

    // Load reads the chat's history and queue. Entries that arrived while it
    // read stay, after the ones it read.
    async Task Load(string id)
    {
        var at = opened;
        var (queueSeen, wholeSeen) = (queueNews, wholeNews);
        var reading = Task.Run(() => (xenon.Call<Entry[]>("history", new { chat = id }), xenon.Call<Queued[]>("queue", new { chat = id })));
        if (await Task.WhenAny(reading, Task.Delay(slowToOpen)) != reading && at == opened)
        {
            loading = true;
            Show();
        }
        try
        {
            var (read, queue) = await reading;
            if (at != opened)
            {
                return;
            }
            if (wholeNews == wholeSeen)
            {
                var arrived = entries.ToList();
                entries.Clear();
                lines.Clear();
                Add(read);
                Add(arrived);
            }
            if (queueNews == queueSeen)
            {
                ShowQueue(queue);
            }
        }
        catch (InvalidOperationException e)
        {
            if (at == opened)
            {
                trouble = (Words.CouldntOpen, e.Message);
            }
        }
        if (at == opened)
        {
            loading = false;
            Show();
            ScrollToEnd();
        }
    }

    // OnEvent takes Go's chat events; those of other chats only keep their turns.
    public void OnEvent(string topic, JsonElement body)
    {
        var chat = body.GetProperty("chat").GetString()!;
        if (topic == "turn")
        {
            var turn = body.Deserialize<Turn>(GoJson.Options)!;
            turns[chat] = turn;
            NoteLackedAccess(turn);
        }
        if (chat != Id)
        {
            return;
        }
        var atEnd = AtEnd();
        switch (topic)
        {
            case "turn":
                if (!Running)
                {
                    DropSteps();
                }
                break;
            case "history":
                OnHistory(body.Deserialize<HistoryNews>(GoJson.Options)!);
                break;
            case "step":
                AddStep(body.Deserialize<StepNews>(GoJson.Options)!.Parts);
                break;
            case "queue":
                queueNews++;
                ShowQueue(body.Deserialize<QueueNews>(GoJson.Options)!.Queue);
                break;
        }
        Show();
        if (atEnd)
        {
            ScrollToEnd();
        }
    }

    // NoteLackedAccess offers Continue in the chat of a turn this device ran,
    // once it ends, if a tool lacked access meanwhile. A device runs one turn
    // at a time, so the tool that lacked access ran in the turn that just
    // ended here.
    void NoteLackedAccess(Turn turn)
    {
        if (!turn.Running && Here(turn.Device) && Tools.LackedAccess)
        {
            Tools.LackedAccess = false;
            continueIn = turn.Chat;
        }
    }

    // OnHistory adds the entries just stored, or shows the whole history
    // again after a fork. xenon's entry takes the place of its steps.
    void OnHistory(HistoryNews news)
    {
        if (news.Whole)
        {
            wholeNews++;
            entries.Clear();
            lines.Clear();
        }
        Add(news.Entries);
        if (news.Entries.Any(entry => entry.Author == "xenon"))
        {
            DropSteps();
        }
    }

    void Add(IEnumerable<Entry> more)
    {
        foreach (var entry in more)
        {
            if (entries.Exists(shown => shown.Id == entry.Id))
            {
                continue;
            }
            entries.Add(entry);
            foreach (var line in Lines.Of(entry))
            {
                lines.Add(line);
            }
        }
    }

    // AddStep adds a piece of the running turn's reply, its text or thoughts.
    void AddStep(Part[] parts)
    {
        foreach (var part in parts)
        {
            var shown = part.Thought ? thinking : replying;
            shown.Text += part.Text;
            shown.IsVisible = true;
        }
    }

    // DropSteps clears the streamed reply, once its entry is stored or the
    // turn has ended.
    void DropSteps()
    {
        thinking.Text = replying.Text = "";
        thinking.IsVisible = replying.IsVisible = false;
    }

    void ShowQueue(Queued[] queue)
    {
        queued = queue;
        sending.RemoveAll(message => queue.Any(waits => waits.Id == message.Id));
        ShowWaiting();
    }

    // ShowWaiting shows the queue, then the messages still on their way to it.
    void ShowWaiting()
    {
        waiting.ItemsSource = queued
            .Select(message => new Waiting(message.Id, message.Text, Caption(message), CanTakeBack: true))
            .Concat(sending)
            .ToArray();
    }

    string Caption(Queued message) => Here(message.From) ? Words.Waiting : Words.WaitingFrom(message.From);

    // Here says whether device is this one; a device that hasn't joined yet is "".
    bool Here(string device) => device == "" || device == node.Name;

    // Show brings everything that follows from the turn, the queue and the
    // box up to date.
    void Show()
    {
        var turn = Id == null ? null : turns.GetValueOrDefault(Id);
        var running = Running;
        loadingBar.IsVisible = loading;
        working.IsVisible = running;
        workingText.Text = turn == null || Here(turn.Device) ? Words.Working : Words.WorkingOn(turn.Device);
        note.Text = turn?.State switch
        {
            // A reply stopped part way already says so under its text.
            "stopped" when entries.LastOrDefault()?.Stopped == true => null,
            "stopped" => Words.Stopped,
            "away" => Words.Away(turn.Device),
            _ => null,
        };
        note.IsVisible = note.Text != null;
        var shownTrouble = trouble ?? (turn?.State == "failed" ? (Words.Failed, turn.Error ?? "") : null);
        ShowTrouble(shownTrouble);
        continueButton.IsVisible = Id != null && Id == continueIn && !running;
        empty.IsVisible = lines.Count == 0 && queued.Length + sending.Count == 0 && !running && !loading && shownTrouble == null;
        ShowButtons(running);
    }

    void ShowTrouble((string Headline, string Why)? shown)
    {
        troubleView.IsVisible = shown != null;
        troubleHeadline.Text = shown?.Headline;
        troubleWhy.Text = shown?.Why;
        troubleWhy.IsVisible = !string.IsNullOrEmpty(shown?.Why);
    }

    // ShowButtons shows Stop while a turn runs, and Send when none does or
    // there is something to send. A button that hides hands focus to the box.
    void ShowButtons(bool running)
    {
        var focusWasOnButton = stop.IsFocused || send.IsFocused;
        stop.IsVisible = running;
        send.IsVisible = !running || !string.IsNullOrWhiteSpace(input.Text);
        send.IsEnabled = !StartingChat;
        if (focusWasOnButton && !(stop.IsFocused || send.IsFocused))
        {
            input.Focus();
        }
    }

    // AtEnd says whether the chat is scrolled to its newest line, so new
    // lines can keep it there without pulling back someone reading above.
    bool AtEnd() => scroll.Offset.Y >= scroll.Extent.Height - scroll.Viewport.Height - 8;

    void ScrollToEnd() => Dispatcher.UIThread.Post(scroll.ScrollToEnd, DispatcherPriority.Background);
}
