using System.Text.Json;
using System.Text.Json.Nodes;

namespace MINIKeyboard.Views;

/// <summary>
/// What settings from outside the repository keep, in a small JSON file of their own beside the app's settings — so the
/// app's own file never holds their keys, and they never see the app's. Read once; written on every change.
/// </summary>
public sealed class ExtraSettingsFile : IExtraSettingsStore
{
    private static readonly JsonSerializerOptions Indented = new() { WriteIndented = true };

    private readonly string path;
    private readonly JsonObject values;

    private ExtraSettingsFile(string path, JsonObject values)
    {
        this.path = path;
        this.values = values;
    }

    /// <summary>A file that can't be read starts empty.</summary>
    public static ExtraSettingsFile Load(string path)
    {
        JsonObject? values = null;
        try
        {
            values = JsonNode.Parse(File.ReadAllText(path)) as JsonObject;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
        }
        return new ExtraSettingsFile(path, values ?? new JsonObject());
    }

    public string? GetString(string key) =>
        values[key] is JsonValue value && value.TryGetValue(out string? text) ? text : null;

    public bool? GetBool(string key) => values[key] is JsonValue value && value.TryGetValue(out bool flag) ? flag : null;

    public int? GetInt(string key) => values[key] is JsonValue value && value.TryGetValue(out int number) ? number : null;

    public void SetString(string key, string value) => Set(key, JsonValue.Create(value));

    public void SetBool(string key, bool value) => Set(key, JsonValue.Create(value));

    public void SetInt(string key, int value) => Set(key, JsonValue.Create(value));

    public void Remove(string key)
    {
        if (values.Remove(key))
            Save();
    }

    private void Set(string key, JsonNode? value)
    {
        values[key] = value;
        Save();
    }

    /// <summary>Written beside and moved over, so a crash never leaves half a file; a write that fails is dropped.</summary>
    private void Save()
    {
        var partial = Path.ChangeExtension(path, ".json.partial");
        try
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } directory)
                Directory.CreateDirectory(directory);
            File.WriteAllText(partial, values.ToJsonString(Indented));
            File.Move(partial, path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }
}
