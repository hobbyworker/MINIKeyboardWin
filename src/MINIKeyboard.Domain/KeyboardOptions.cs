using System.Globalization;

namespace MINIKeyboard.Domain;

/// <summary>
/// Which keyboard a keyboard's options belong to — as far as the keyboard tells. A 884x keyboard that answers
/// identification is its USB ID and its answer, the 1189:8890 its USB ID and the report ID its descriptor declares (the
/// firmware's branch), and a 884x keyboard that doesn't answer its USB ID alone. Two keyboards that tell the same share
/// their options: these keyboards carry no serial number.
/// </summary>
public abstract record KeyboardModel : IComparable<KeyboardModel>
{
    private KeyboardModel(UsbIdentity usb) => Usb = usb;

    public UsbIdentity Usb { get; }

    public sealed record K8890(UsbIdentity Usb, byte ReportId) : KeyboardModel(Usb);

    public sealed record Identified(UsbIdentity Usb, KeyboardIdentity Identity) : KeyboardModel(Usb);

    public sealed record Unidentified(UsbIdentity Usb) : KeyboardModel(Usb);

    public static KeyboardModel Of(UsbIdentity usb, KeyboardIdentification identification) =>
        (identification.Commands, identification.Identity) switch
        {
            (CommandSet.Packets packets, _) => new K8890(usb, packets.ReportId),
            (_, { } identity) => new Identified(usb, identity),
            _ => new Unidentified(usb),
        };

    /// <summary>Whether any option applies — none does to a keyboard that doesn't answer.</summary>
    public bool HasOptions => this is not Unidentified;

    /// <summary>How it is kept: "1189:8890/r3", "1189:8840/3-1-77", "1189:8840".</summary>
    public string StorageKey => this switch
    {
        K8890 k8890 => $"{Usb}/r{k8890.ReportId}",
        Identified { Identity: var identity } =>
            $"{Usb}/{identity.KeyCount}-{identity.KnobCount}-{identity.Kind}",
        _ => Usb.ToString(),
    };

    /// <summary>The model <see cref="StorageKey"/> names; null for anything else.</summary>
    public static KeyboardModel? Parse(string storageKey)
    {
        var parts = storageKey.Split('/');
        var ids = parts[0].Split(':');
        if (parts.Length > 2 || ids.Length != 2
            || !ushort.TryParse(ids[0], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var vendor)
            || !ushort.TryParse(ids[1], NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var product))
        {
            return null;
        }
        var usb = new UsbIdentity(vendor, product);
        if (parts.Length == 1)
            return new Unidentified(usb);
        var rest = parts[1];
        if (rest.StartsWith('r'))
        {
            return byte.TryParse(rest.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out var reportId)
                ? new K8890(usb, reportId)
                : null;
        }
        var numbers = rest.Split('-');
        if (numbers.Length != 3)
            return null;
        var values = new byte[3];
        for (var index = 0; index < 3; index++)
        {
            if (!byte.TryParse(numbers[index], NumberStyles.None, CultureInfo.InvariantCulture, out values[index]))
                return null;
        }
        return new Identified(usb, new KeyboardIdentity(values[0], values[1], values[2]));
    }

    /// <summary>By USB ID, then the 8890's report IDs 3, 0, 2 as the simulator lists them, then by answer.</summary>
    public int CompareTo(KeyboardModel? other)
    {
        if (other is null)
            return 1;
        return Order(this).CompareTo(Order(other));

        static (int, int, int, int, int, int) Order(KeyboardModel model)
        {
            var usb = (model.Usb.VendorId << 16) | model.Usb.ProductId;
            return model switch
            {
                K8890 { ReportId: var reportId } =>
                    (usb, 0, reportId switch { 3 => 0, 0 => 1, 2 => 2, _ => reportId + 3 }, 0, 0, 0),
                Identified { Identity: var identity } =>
                    (usb, 1, 0, identity.KeyCount, identity.KnobCount, identity.Kind),
                _ => (usb, 2, 0, 0, 0, 0),
            };
        }
    }
}

/// <summary>How a 884x keyboard that answers identification is talked to.</summary>
public enum RecordFormatChoice
{
    /// <summary>
    /// By its type: 10 and above the standard records, below 10 the legacy ones (the cross-platform app's later builds'
    /// rule). A type the app hasn't been tried on is asked in that format first and, when it doesn't answer, in the
    /// other.
    /// </summary>
    Automatic,

    Legacy,

    Standard,
}

/// <summary>How the format a 884x keyboard is talked in was settled.</summary>
public enum FormatSettlement
{
    /// <summary>
    /// By the keyboard's type, which the app knows — or there was no choice: the 8890, or a keyboard that doesn't
    /// answer.
    /// </summary>
    ByType,

    /// <summary>The user chose it.</summary>
    Chosen,

    /// <summary>Asked: the keyboard answered a read in it.</summary>
    Answered,

    /// <summary>Asked in both formats, the keyboard answered neither: the format its type suggests stands.</summary>
    Unanswered,
}

/// <summary>What a 1189:8890 can be given beyond what the vendor's Windows tool offers.</summary>
public enum K8890Extension
{
    /// <summary>F13–F24 (0x68–0x73): the key packet carries the key's usage as it is.</summary>
    FunctionKeys,

    /// <summary>
    /// The cross-platform app's other fifteen media keys: report ID 3 takes any consumer usage in two bytes. The other
    /// report IDs take codes of their own, known for six keys only.
    /// </summary>
    MediaKeys,
}

/// <summary>Whether an extension works on a report ID.</summary>
public enum ExtensionAvailability
{
    /// <summary>Seen to work on a keyboard of this report ID.</summary>
    Tested,

    /// <summary>It can be written, but nobody has seen it work on this report ID.</summary>
    Untested,

    /// <summary>What to write isn't known.</summary>
    Unavailable,
}

public static class K8890Extensions
{
    public static IReadOnlyList<K8890Extension> All { get; } = [K8890Extension.FunctionKeys, K8890Extension.MediaKeys];

    extension(K8890Extension kind)
    {
        /// <summary>
        /// F13–F24 and the media keys were seen to work on a report ID 3 keyboard — the media keys' usages arrive as
        /// written, with a second byte of 01 or 02.
        /// </summary>
        public ExtensionAvailability Availability(byte reportId) => (kind, reportId) switch
        {
            (K8890Extension.FunctionKeys, 3) => ExtensionAvailability.Tested,
            (K8890Extension.FunctionKeys, _) => ExtensionAvailability.Untested,
            (K8890Extension.MediaKeys, 3) => ExtensionAvailability.Tested,
            _ => ExtensionAvailability.Unavailable,
        };
    }
}

/// <summary>
/// The options of one keyboard (<see cref="KeyboardModel"/>). Each applies to the keyboards it names; the rest are kept
/// as they are.
/// </summary>
/// <param name="RecordFormat">A 884x keyboard that answers identification.</param>
/// <param name="PreventsLightingKeyRepeat">
/// The 1189:8890: after a lighting save, one more save with no key in it, which stops the key repeat that save leaves.
/// </param>
/// <param name="FunctionKeys">The 1189:8890: F13–F24.</param>
/// <param name="MediaKeys">The 1189:8890: the other media keys — report ID 3 only.</param>
public sealed record KeyboardOptions(
    RecordFormatChoice RecordFormat, bool PreventsLightingKeyRepeat, bool FunctionKeys, bool MediaKeys)
{
    /// <summary>
    /// What a keyboard starts with: the format by its type, the workaround on, and what was seen to work on its report
    /// ID.
    /// </summary>
    public static KeyboardOptions Defaults(KeyboardModel model)
    {
        byte? reportId = model is KeyboardModel.K8890 k8890 ? k8890.ReportId : null;
        return new KeyboardOptions(
            RecordFormatChoice.Automatic,
            PreventsLightingKeyRepeat: true,
            FunctionKeys: reportId is { } id && K8890Extension.FunctionKeys.Availability(id) == ExtensionAvailability.Tested,
            MediaKeys: reportId is { } other && K8890Extension.MediaKeys.Availability(other) == ExtensionAvailability.Tested);
    }

    public bool IsOn(K8890Extension extension) =>
        extension == K8890Extension.FunctionKeys ? FunctionKeys : MediaKeys;

    public KeyboardOptions With(K8890Extension extension, bool isOn) =>
        extension == K8890Extension.FunctionKeys ? this with { FunctionKeys = isOn } : this with { MediaKeys = isOn };
}
