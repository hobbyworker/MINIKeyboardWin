using MINIKeyboard.Domain;

namespace MINIKeyboard.Presentation;

// Settings ▸ Keyboards and the communication line of Keyboard Information, in the presentation's own types.

/// <summary>How the app talks to a 884x keyboard that answers identification, as the user picks it.</summary>
public enum CommunicationChoice
{
    /// <summary>By the keyboard's type; a type the app hasn't been tried on is asked in both formats.</summary>
    Automatic,

    Legacy,

    Standard,
}

public static class CommunicationChoices
{
    public static IReadOnlyList<CommunicationChoice> All { get; } =
        [CommunicationChoice.Automatic, CommunicationChoice.Legacy, CommunicationChoice.Standard];

    internal static CommunicationChoice Of(RecordFormatChoice choice) => choice switch
    {
        RecordFormatChoice.Legacy => CommunicationChoice.Legacy,
        RecordFormatChoice.Standard => CommunicationChoice.Standard,
        _ => CommunicationChoice.Automatic,
    };

    extension(CommunicationChoice choice)
    {
        internal RecordFormatChoice RecordFormat() => choice switch
        {
            CommunicationChoice.Legacy => RecordFormatChoice.Legacy,
            CommunicationChoice.Standard => RecordFormatChoice.Standard,
            _ => RecordFormatChoice.Automatic,
        };
    }
}

/// <summary>The records a keyboard is talked to in.</summary>
public enum CommunicationFormat
{
    Standard,
    Legacy,
}

/// <summary>How the format in use was settled.</summary>
public enum CommunicationSettlement
{
    /// <summary>By its type, which the app knows.</summary>
    ByType,

    /// <summary>As the user picked.</summary>
    Chosen,

    /// <summary>It answered a read in this format.</summary>
    Answered,

    /// <summary>It answered a read in neither format; this is what its type suggests.</summary>
    Unanswered,
}

/// <summary>
/// How the app talks to a 884x keyboard that answers: what the user picked and, while it is connected, what is in use
/// and how that was settled.
/// </summary>
/// <param name="InUse">Null while the keyboard isn't connected.</param>
/// <param name="Settlement">Null while the keyboard isn't connected.</param>
public sealed record CommunicationState(
    CommunicationChoice Choice, CommunicationFormat? InUse, CommunicationSettlement? Settlement)
{
    internal static CommunicationState Of(RecordFormatChoice choice, KeyboardIdentification? identification)
    {
        CommunicationFormat? format = identification?.Commands switch
        {
            CommandSet.Records { Format: RecordFormat.Standard } => CommunicationFormat.Standard,
            CommandSet.Records { Format: RecordFormat.Legacy } => CommunicationFormat.Legacy,
            _ => null,
        };
        CommunicationSettlement? settlement = format is null || identification is null
            ? null
            : identification.Settlement switch
            {
                FormatSettlement.Chosen => CommunicationSettlement.Chosen,
                FormatSettlement.Answered => CommunicationSettlement.Answered,
                FormatSettlement.Unanswered => CommunicationSettlement.Unanswered,
                _ => CommunicationSettlement.ByType,
            };
        return new CommunicationState(CommunicationChoices.Of(choice), format, settlement);
    }
}

/// <summary>What the 1189:8890 can be given beyond its vendor tool.</summary>
public enum KeyExtension
{
    /// <summary>F13–F24.</summary>
    FunctionKeys,

    /// <summary>The other fifteen media keys.</summary>
    MediaKeys,
}

/// <summary>Whether an extension was seen to work on a keyboard of the report ID.</summary>
public enum ExtensionState
{
    Tested,

    /// <summary>It can be written, but nobody has seen it work on the report ID: it comes with a warning.</summary>
    Untested,

    /// <summary>What to write isn't known: it can't be turned on.</summary>
    Unavailable,
}

internal static class KeyExtensions
{
    public static KeyExtension Of(K8890Extension extension) =>
        extension == K8890Extension.FunctionKeys ? KeyExtension.FunctionKeys : KeyExtension.MediaKeys;

    public static K8890Extension Domain(this KeyExtension kind) =>
        kind == KeyExtension.FunctionKeys ? K8890Extension.FunctionKeys : K8890Extension.MediaKeys;

    public static ExtensionState Of(ExtensionAvailability availability) => availability switch
    {
        ExtensionAvailability.Tested => ExtensionState.Tested,
        ExtensionAvailability.Untested => ExtensionState.Untested,
        _ => ExtensionState.Unavailable,
    };
}

public sealed record ExtensionSetting(KeyExtension Kind, bool IsOn, ExtensionState Availability);

/// <summary>What one keyboard's options are about.</summary>
public abstract record KeyboardSettingsKind
{
    private KeyboardSettingsKind() { }

    public sealed record K8890(byte ReportId, bool PreventsLightingKeyRepeat, EquatableList<ExtensionSetting> Extensions)
        : KeyboardSettingsKind;

    public sealed record Identified(byte Keys, byte Knobs, byte Kind, CommunicationState Communication)
        : KeyboardSettingsKind;
}

/// <summary>One keyboard's options in Settings ▸ Keyboards: a keyboard connected before, or the one connected now.</summary>
/// <param name="Id">
/// Which keyboard it is (<see cref="KeyboardModel.StorageKey"/>, after <see cref="SimulatorPrefix"/> for a simulated
/// one).
/// </param>
/// <param name="Usb">"1189:8890".</param>
/// <param name="IsSimulated">A simulated keyboard, whose options are its own and kept only while the app runs.</param>
public sealed record KeyboardSettings(
    string Id, string Usb, KeyboardSettingsKind Kind, bool IsConnected, bool IsSimulated)
{
    /// <summary>What the ID of a simulated keyboard starts with.</summary>
    internal const string SimulatorPrefix = "simulator:";

    internal static KeyboardSettings Of(
        KeyboardModel model, KeyboardOptions options, bool isSimulated, KeyboardIdentification? connected)
    {
        KeyboardSettingsKind kind = model switch
        {
            KeyboardModel.K8890 { ReportId: var reportId } => new KeyboardSettingsKind.K8890(
                reportId,
                options.PreventsLightingKeyRepeat,
                [
                    .. K8890Extensions.All.Select(extension =>
                    {
                        var availability = extension.Availability(reportId);
                        return new ExtensionSetting(
                            KeyExtensions.Of(extension),
                            availability != ExtensionAvailability.Unavailable && options.IsOn(extension),
                            KeyExtensions.Of(availability));
                    }),
                ]),
            KeyboardModel.Identified { Identity: var identity } => new KeyboardSettingsKind.Identified(
                identity.KeyCount,
                identity.KnobCount,
                identity.Kind,
                CommunicationState.Of(options.RecordFormat, connected)),
            // Not listed: nothing applies (KeyboardModel.HasOptions).
            _ => new KeyboardSettingsKind.Identified(
                0, 0, 0, CommunicationState.Of(RecordFormatChoice.Automatic, null)),
        };
        return new KeyboardSettings(
            isSimulated ? SimulatorPrefix + model.StorageKey : model.StorageKey,
            model.Usb.ToString(),
            kind,
            connected is not null,
            isSimulated);
    }
}
