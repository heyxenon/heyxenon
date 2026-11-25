using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GitCredentialManager;

namespace Xenon;

// ModelPicker lists the models from Call("models"). The pick is saved to
// model.json and the API key to the system credential store. People see a
// provider as a "service"; Go and model.json call it a provider.
sealed partial class ModelPicker : UserControl
{
    // Provider and Model are Go's answer to "models"; Picked is model.json.
    record Model(string Id, string Name);
    record Provider(string Id, string Name, Model[] Models);
    record Picked(string Provider, string Model);

    // Choice is the "model" setting Go starts with; Name is the model's ID.
    public record Choice(string Provider, string Name, string Key);

    static readonly string file = Path.Combine(Node.Home, "model.json");
    static readonly ICredentialStore keys = CredentialManager.Create("xenon");
    static readonly JsonSerializerOptions web = new(JsonSerializerDefaults.Web);

    Provider[] providers = [];
    readonly Action onSaved;
    readonly Action? onCancel;

    // Saved returns the saved model and its key, or null.
    public static Choice? Saved()
    {
        if (!File.Exists(file))
        {
            return null;
        }
        var saved = JsonSerializer.Deserialize<Picked>(File.ReadAllText(file), web)!;
        var key = keys.Get(saved.Provider, "key")?.Password;
        return key == null ? null : new Choice(saved.Provider, saved.Model, key);
    }

    static void Save(Provider provider, Model model, string key)
    {
        keys.AddOrUpdate(provider.Id, "key", key);
        Directory.CreateDirectory(Node.Home);
        File.WriteAllText(file, JsonSerializer.Serialize(new Picked(provider.Id, model.Id), web));
    }

    // onCancel, when given, lets the person keep the model they have.
    public ModelPicker(Bind xenon, Action onSaved, Action? onCancel = null)
    {
        InitializeComponent();
        this.onSaved = onSaved;
        this.onCancel = onCancel;
        cancel.IsVisible = onCancel != null;
        _ = ListProviders(xenon);
    }

    // ListProviders asks Go for the providers off the UI thread, then offers them.
    async Task ListProviders(Bind xenon)
    {
        try
        {
            providers = await Task.Run(() => JsonSerializer.Deserialize<Provider[]>(xenon.Call("models", "{}"), web)!);
        }
        catch (InvalidOperationException e)
        {
            failed.Text = Words.CouldntListModels(e.Message);
            failed.IsVisible = true;
            return;
        }
        providerBox.ItemsSource = providers.Select(provider => provider.Name).ToArray();
        providerBox.IsEnabled = true;
        providerBox.Focus();
    }

    Provider? ChosenProvider => providerBox.SelectedIndex < 0 ? null : providers[providerBox.SelectedIndex];

    void OnProviderChanged(object? sender, SelectionChangedEventArgs e)
    {
        modelBox.ItemsSource = ChosenProvider?.Models.Select(model => model.Name).ToArray();
        modelBox.IsEnabled = ChosenProvider != null;
        save.IsEnabled = Ready();
    }

    void OnModelOrKeyChanged(object? sender, RoutedEventArgs e) => save.IsEnabled = Ready();

    bool Ready() => ChosenProvider != null && modelBox.SelectedIndex >= 0 && !string.IsNullOrWhiteSpace(keyBox.Text);

    void OnCancel(object? sender, RoutedEventArgs e) => onCancel?.Invoke();

    // Save is enabled only once Ready.
    void OnSave(object? sender, RoutedEventArgs e)
    {
        var chosen = ChosenProvider!;
        Save(chosen, chosen.Models[modelBox.SelectedIndex], keyBox.Text!.Trim());
        onSaved();
    }
}
