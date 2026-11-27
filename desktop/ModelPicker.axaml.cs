using System.Text.Json;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GitCredentialManager;

namespace Xenon;

// Saves the pick to model.json and the API key to the system credential store.
sealed partial class ModelPicker : UserControl
{
    // Provider and Model mirror Go's "models"; Picked mirrors model.json.
    record Model(string Id, string Name);
    record Provider(string Id, string Name, Model[] Models);
    record Picked(string Provider, string Model);

    // Name is the model's ID, as Go's "model" setting expects.
    public record Choice(string Provider, string Name, string Key);

    static readonly string file = Path.Combine(Node.Home, "model.json");
    static readonly ICredentialStore keys = CredentialManager.Create("xenon");

    Provider[] providers = [];
    readonly Action onSaved;
    readonly Action? onCancel;

    public static Choice? Saved()
    {
        if (!File.Exists(file))
        {
            return null;
        }
        var saved = JsonSerializer.Deserialize<Picked>(File.ReadAllText(file), GoJson.Options)!;
        var key = keys.Get(saved.Provider, "key")?.Password;
        return key == null ? null : new Choice(saved.Provider, saved.Model, key);
    }

    static void Save(Provider provider, Model model, string key)
    {
        keys.AddOrUpdate(provider.Id, "key", key);
        Directory.CreateDirectory(Node.Home);
        File.WriteAllText(file, JsonSerializer.Serialize(new Picked(provider.Id, model.Id), GoJson.Options));
    }

    // onCancel is null when there is no model to keep.
    public ModelPicker(Bind xenon, Action onSaved, Action? onCancel = null)
    {
        InitializeComponent();
        this.onSaved = onSaved;
        this.onCancel = onCancel;
        cancel.IsVisible = onCancel != null;
        _ = ListProviders(xenon);
    }

    async Task ListProviders(Bind xenon)
    {
        try
        {
            providers = await Task.Run(() => xenon.Call<Provider[]>("models", new { }));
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

    // Does nothing until the providers are listed and the box is enabled.
    public void FocusFirst() => providerBox.Focus();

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

    void OnSave(object? sender, RoutedEventArgs e)
    {
        var chosen = ChosenProvider!;
        Save(chosen, chosen.Models[modelBox.SelectedIndex], keyBox.Text!.Trim());
        onSaved();
    }
}
