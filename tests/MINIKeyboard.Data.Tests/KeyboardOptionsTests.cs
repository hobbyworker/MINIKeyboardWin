using MINIKeyboard.Domain;

namespace MINIKeyboard.Data.Tests;

/// <summary>Each keyboard's options in their file.</summary>
public sealed class KeyboardOptionsTests : IDisposable
{
    private static readonly KeyboardModel K8890Three = new KeyboardModel.K8890(KeyboardFamilies.K8890Usb, 3);
    private static readonly KeyboardModel K8890Zero = new KeyboardModel.K8890(KeyboardFamilies.K8890Usb, 0);

    private readonly string directory = Path.Combine(Path.GetTempPath(), $"minikeyboard-{Guid.NewGuid():N}");

    private string FilePath => Path.Combine(directory, "keyboards.json");

    public void Dispose()
    {
        if (Directory.Exists(directory))
            Directory.Delete(directory, recursive: true);
    }

    [Fact]
    public void TheWorkaroundBefore130IsWhereEach8890Starts()
    {
        var store = new FileKeyboardOptions(FilePath, () => false);
        Assert.False(store.Options(K8890Three).PreventsLightingKeyRepeat);
        Assert.False(store.Options(K8890Zero).PreventsLightingKeyRepeat);
        store.Save(store.Options(K8890Zero) with { PreventsLightingKeyRepeat = true }, K8890Zero);
        Assert.True(store.Options(K8890Zero).PreventsLightingKeyRepeat);
        Assert.False(store.Options(K8890Three).PreventsLightingKeyRepeat);
        Assert.True(new FileKeyboardOptions(FilePath).Options(K8890Three).PreventsLightingKeyRepeat);
    }

    /// <summary>Only what differs from where a keyboard starts is kept, so a later default reaches those who never set it.</summary>
    [Fact]
    public void OnlyWhatWasSetIsKept()
    {
        var store = new FileKeyboardOptions(FilePath);
        var options = store.Options(K8890Three) with { MediaKeys = false };
        store.Save(options, K8890Three);
        var usb = new UsbIdentity(0x1189, 0x8840);
        var model = new KeyboardModel.Identified(usb, new KeyboardIdentity(3, 1, 77));
        store.Save(store.Options(model) with { RecordFormat = RecordFormatChoice.Legacy }, model);
        Assert.Equal(options, new FileKeyboardOptions(FilePath).Options(K8890Three));
        Assert.Equal(RecordFormatChoice.Legacy, new FileKeyboardOptions(FilePath).Options(model).RecordFormat);
        Assert.Equal(
            """
            {
              "knownKeyboards": [],
              "keyboardOptions": {
                "1189:8840/3-1-77": {
                  "recordFormat": "legacy"
                },
                "1189:8890/r3": {
                  "mediaKeys": false
                }
              }
            }
            """.ReplaceLineEndings("\n"),
            File.ReadAllText(FilePath));
        Assert.False(File.Exists(Path.Combine(directory, "keyboards.json.partial")));
    }

    [Fact]
    public void KnownKeyboardsAreKeptOnce()
    {
        var store = new FileKeyboardOptions(FilePath);
        var model = new KeyboardModel.Identified(new UsbIdentity(0x1189, 0x8840), new KeyboardIdentity(3, 1, 77));
        store.Remember(model);
        store.Remember(model);
        store.Remember(K8890Three);
        Assert.Equal([model, K8890Three], new FileKeyboardOptions(FilePath).KnownModels());
    }

    [Fact]
    public void AFileThatCannotBeReadIsEmpty()
    {
        Directory.CreateDirectory(directory);
        File.WriteAllText(FilePath, """{"knownKeyboards": "1189:8890/r3"}""");
        var store = new FileKeyboardOptions(FilePath);
        Assert.Empty(store.KnownModels());
        Assert.Equal(KeyboardOptions.Defaults(K8890Three), store.Options(K8890Three));
    }
}
