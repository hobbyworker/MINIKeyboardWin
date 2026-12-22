using System.Text.Json;
using System.Text.Json.Serialization;
using MINIKeyboard.Domain;

namespace MINIKeyboard.Data;

/// <summary>
/// Each keyboard's options and the keyboards connected before, in a JSON file:
/// <c>{"knownKeyboards": ["1189:8890/r3"], "keyboardOptions": {"1189:8890/r3": {"preventsLightingKeyRepeat": false}}}</c>
/// — by <see cref="KeyboardModel.StorageKey"/>, only what the user set; the rest is what the keyboard starts with.
/// Before 1.3.0 the 8890's workaround was one setting for every keyboard: a keyboard that has no value of its own
/// starts from it (<paramref name="legacyLightingKeyRepeat"/>). A file that can't be read is treated as empty; a write
/// that fails is dropped.
/// </summary>
/// <param name="path">The file.</param>
/// <param name="legacyLightingKeyRepeat">The one setting before 1.3.0, when there is one.</param>
public sealed class FileKeyboardOptions(string path, Func<bool?>? legacyLightingKeyRepeat = null)
    : IKeyboardOptionsRepository
{
    private readonly Lock gate = new();

    public KeyboardOptions Options(KeyboardModel model)
    {
        var options = Baseline(model);
        lock (gate)
        {
            if (!Load().KeyboardOptions.TryGetValue(model.StorageKey, out var stored))
                return options;
            if (stored.RecordFormat is { } format && ParseFormat(format) is { } choice)
                options = options with { RecordFormat = choice };
            if (stored.PreventsLightingKeyRepeat is { } prevents)
                options = options with { PreventsLightingKeyRepeat = prevents };
            if (stored.FunctionKeys is { } functionKeys)
                options = options with { FunctionKeys = functionKeys };
            if (stored.MediaKeys is { } mediaKeys)
                options = options with { MediaKeys = mediaKeys };
            return options;
        }
    }

    /// <summary>
    /// Keeps what differs from what the keyboard would start with, and what was kept before — so a default that changes
    /// in a later version changes for those who never set it.
    /// </summary>
    public void Save(KeyboardOptions options, KeyboardModel model)
    {
        var start = Baseline(model);
        lock (gate)
        {
            var file = Load();
            var stored = file.KeyboardOptions.TryGetValue(model.StorageKey, out var kept) ? kept : new StoredOptions();
            if (options.RecordFormat != start.RecordFormat || stored.RecordFormat is not null)
                stored.RecordFormat = FormatName(options.RecordFormat);
            if (options.PreventsLightingKeyRepeat != start.PreventsLightingKeyRepeat
                || stored.PreventsLightingKeyRepeat is not null)
            {
                stored.PreventsLightingKeyRepeat = options.PreventsLightingKeyRepeat;
            }
            if (options.FunctionKeys != start.FunctionKeys || stored.FunctionKeys is not null)
                stored.FunctionKeys = options.FunctionKeys;
            if (options.MediaKeys != start.MediaKeys || stored.MediaKeys is not null)
                stored.MediaKeys = options.MediaKeys;
            file.KeyboardOptions[model.StorageKey] = stored;
            Write(file);
        }
    }

    public IReadOnlyList<KeyboardModel> KnownModels()
    {
        lock (gate)
            return [.. Load().KnownKeyboards.Select(KeyboardModel.Parse).OfType<KeyboardModel>()];
    }

    public void Remember(KeyboardModel model)
    {
        lock (gate)
        {
            var file = Load();
            if (file.KnownKeyboards.Contains(model.StorageKey))
                return;
            file.KnownKeyboards.Add(model.StorageKey);
            Write(file);
        }
    }

    /// <summary>What a keyboard starts with, before anything set for it.</summary>
    private KeyboardOptions Baseline(KeyboardModel model)
    {
        var options = KeyboardOptions.Defaults(model);
        return legacyLightingKeyRepeat?.Invoke() is { } legacy
            ? options with { PreventsLightingKeyRepeat = legacy }
            : options;
    }

    private static string FormatName(RecordFormatChoice choice) => choice switch
    {
        RecordFormatChoice.Legacy => "legacy",
        RecordFormatChoice.Standard => "standard",
        _ => "automatic",
    };

    private static RecordFormatChoice? ParseFormat(string name) => name switch
    {
        "automatic" => RecordFormatChoice.Automatic,
        "legacy" => RecordFormatChoice.Legacy,
        "standard" => RecordFormatChoice.Standard,
        _ => null,
    };

    private StoredKeyboards Load()
    {
        try
        {
            using var file = File.OpenRead(path);
            return JsonSerializer.Deserialize(file, KeyboardOptionsJson.Default.StoredKeyboards) ?? new();
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            return new();
        }
    }

    private void Write(StoredKeyboards file)
    {
        var sorted = new StoredKeyboards
        {
            KnownKeyboards = file.KnownKeyboards,
            KeyboardOptions = new SortedDictionary<string, StoredOptions>(file.KeyboardOptions, StringComparer.Ordinal),
        };
        var json = JsonSerializer.SerializeToUtf8Bytes(sorted, KeyboardOptionsJson.Default.StoredKeyboards);
        // Written beside and moved over, so a crash never leaves half a file.
        var partial = Path.ChangeExtension(path, ".json.partial");
        try
        {
            if (Path.GetDirectoryName(path) is { Length: > 0 } directory)
                Directory.CreateDirectory(directory);
            File.WriteAllBytes(partial, json);
            File.Move(partial, path, overwrite: true);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }
}

internal sealed class StoredKeyboards
{
    [JsonPropertyName("knownKeyboards")]
    public List<string> KnownKeyboards { get; set; } = [];

    [JsonPropertyName("keyboardOptions")]
    public IDictionary<string, StoredOptions> KeyboardOptions { get; set; } =
        new Dictionary<string, StoredOptions>(StringComparer.Ordinal);
}

/// <summary>A value for each option set, none for the others.</summary>
internal sealed class StoredOptions
{
    [JsonPropertyName("recordFormat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? RecordFormat { get; set; }

    [JsonPropertyName("preventsLightingKeyRepeat")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? PreventsLightingKeyRepeat { get; set; }

    [JsonPropertyName("functionKeys")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FunctionKeys { get; set; }

    [JsonPropertyName("mediaKeys")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? MediaKeys { get; set; }
}

/// <summary>Pretty-printed, keys in order.</summary>
[JsonSourceGenerationOptions(WriteIndented = true, NewLine = "\n", RespectNullableAnnotations = true)]
[JsonSerializable(typeof(StoredKeyboards))]
internal sealed partial class KeyboardOptionsJson : JsonSerializerContext;
