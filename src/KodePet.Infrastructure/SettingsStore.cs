using System.Text.Json;
using KodePet.Domain;

namespace KodePet.Infrastructure;

public sealed class SettingsStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public string SettingsDirectory { get; }
    public string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public SettingsStore(string? baseDirectory = null)
    {
        SettingsDirectory = baseDirectory ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KodePet");
    }

    public KodePetSettings Load()
    {
        Directory.CreateDirectory(SettingsDirectory);

        if (!File.Exists(SettingsPath))
        {
            var defaults = new KodePetSettings();
            Save(defaults);
            return defaults;
        }

        var json = File.ReadAllText(SettingsPath);
        return JsonSerializer.Deserialize<KodePetSettings>(json, Options) ?? new KodePetSettings();
    }

    public void Save(KodePetSettings settings)
    {
        Directory.CreateDirectory(SettingsDirectory);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(settings, Options));
    }
}
