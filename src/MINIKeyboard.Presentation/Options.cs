using MINIKeyboard.Domain;

namespace MINIKeyboard.Presentation;

// Settings ▸ Keyboards and the communication line of Keyboard Information: each keyboard's options. A simulated keyboard
// is listed apart from a real one of the same model, with options of its own that are never saved.
public sealed partial class EditorModel
{
    /// <summary>
    /// The keyboards connected before, and the one connected now, each with its options — keyboards nothing applies to
    /// left out.
    /// </summary>
    public IReadOnlyList<KeyboardSettings> KeyboardSettings
    {
        get
        {
            var entries = state.KnownModels.Select(model => new OptionsTarget(model, false)).ToList();
            if (CurrentTarget is { } current && current.Model.HasOptions && !entries.Contains(current))
                entries.Add(current);
            entries.Sort();
            return
            [
                .. entries.Select(target => Presentation.KeyboardSettings.Of(
                    target.Model,
                    OptionsOf(target),
                    target.IsSimulated,
                    target == CurrentTarget ? state.Identification : null)),
            ];
        }
    }

    /// <summary>
    /// Whether the way of talking to the connected keyboard can change now — not while the app identifies, reads or saves
    /// it.
    /// </summary>
    public bool CanChangeCommunication => state.Activity is null;

    /// <summary>
    /// Talks to the keyboard <paramref name="id"/> (<see cref="Presentation.KeyboardSettings.Id"/>) as
    /// <paramref name="choice"/> says. The connected keyboard is read again at once — after asking, when that would drop
    /// changes not saved.
    /// </summary>
    public async Task SetCommunicationAsync(CommunicationChoice choice, string id)
    {
        if (Target(id) is not { Model: KeyboardModel.Identified } target)
            return;
        var options = OptionsOf(target);
        if (options.RecordFormat == choice.RecordFormat())
            return;
        if (target == CurrentTarget)
        {
            if (CanChangeCommunication)
                await SwitchAsync(new KeyboardSwitch.Communication(choice));
        }
        else
        {
            Update(state => SetOptions(state, target, options with { RecordFormat = choice.RecordFormat() }));
        }
    }

    /// <summary>The communication of the connected keyboard, from Keyboard Information.</summary>
    public Task SetCommunicationAsync(CommunicationChoice choice) =>
        CurrentTarget is { } current ? SetCommunicationAsync(choice, current.Id) : Task.CompletedTask;

    /// <summary>Turns the 1189:8890's lighting workaround on or off for the keyboard <paramref name="id"/>.</summary>
    public void SetPreventsLightingKeyRepeat(bool isOn, string id)
    {
        if (Target(id) is not { Model: KeyboardModel.K8890 } target)
            return;
        Update(state => SetOptions(state, target, OptionsOf(target) with { PreventsLightingKeyRepeat = isOn }));
    }

    /// <summary>
    /// Turns one of the 1189:8890's extensions on or off for the keyboard <paramref name="id"/> — not one its report ID
    /// can't take.
    /// </summary>
    public void SetExtension(KeyExtension kind, bool isOn, string id)
    {
        if (Target(id) is not { Model: KeyboardModel.K8890 { ReportId: var reportId } } target
            || kind.Domain().Availability(reportId) == ExtensionAvailability.Unavailable)
        {
            return;
        }
        Update(state => SetOptions(state, target, OptionsOf(target).With(kind.Domain(), isOn)));
    }

    /// <summary>
    /// Whether a lighting save to the connected 1189:8890 ends with the save that stops its key repeat — read at every
    /// write, so a change in Settings applies at once.
    /// </summary>
    public bool PreventsLightingKeyRepeat => state.CurrentOptions?.PreventsLightingKeyRepeat ?? true;

    // Which options

    /// <summary>The connected keyboard, once it is identified.</summary>
    private OptionsTarget? CurrentTarget =>
        state.CurrentModel is { } model ? new OptionsTarget(model, state.KeyboardSource.IsSimulated) : null;

    /// <summary>The keyboard a settings ID names — a simulated one only while it is connected.</summary>
    private OptionsTarget? Target(string id)
    {
        const string prefix = Presentation.KeyboardSettings.SimulatorPrefix;
        if (!id.StartsWith(prefix, StringComparison.Ordinal))
            return KeyboardModel.Parse(id) is { } model ? new OptionsTarget(model, false) : null;
        var simulated = KeyboardModel.Parse(id[prefix.Length..]) is { } named ? new OptionsTarget(named, true) : null;
        return simulated is not null && simulated == CurrentTarget ? simulated : null;
    }

    private KeyboardOptions OptionsOf(OptionsTarget target) => target.IsSimulated
        ? state.SimulatorOptions.GetValueOrDefault(target.Model) ?? KeyboardOptions.Defaults(target.Model)
        : state.OptionsFor(target.Model);

    private void SetOptions(EditorState state, OptionsTarget target, KeyboardOptions options)
    {
        if (target == CurrentTarget)
            SetCurrentOptions(state, target.Model, options);
        else if (!target.IsSimulated)
            SetOptions(state, target.Model, options);
    }
}

/// <summary>A keyboard whose options Settings shows: a real one, or the simulated one connected.</summary>
internal sealed record OptionsTarget(KeyboardModel Model, bool IsSimulated) : IComparable<OptionsTarget>
{
    public string Id => IsSimulated ? KeyboardSettings.SimulatorPrefix + Model.StorageKey : Model.StorageKey;

    /// <summary>By model; a real keyboard before a simulated one of the same model.</summary>
    public int CompareTo(OptionsTarget? other)
    {
        if (other is null)
            return 1;
        return Model == other.Model ? IsSimulated.CompareTo(other.IsSimulated) : Model.CompareTo(other.Model);
    }
}

/// <summary>A simulated keyboard's options as the identification reads them: what was set for it, or what it starts with.</summary>
internal sealed class SimulatorOptions(IReadOnlyDictionary<KeyboardModel, KeyboardOptions> kept) : IKeyboardOptionsRepository
{
    public KeyboardOptions Options(KeyboardModel model) =>
        kept.GetValueOrDefault(model) ?? KeyboardOptions.Defaults(model);

    public void Save(KeyboardOptions options, KeyboardModel model)
    {
    }

    public IReadOnlyList<KeyboardModel> KnownModels() => [];

    public void Remember(KeyboardModel model)
    {
    }
}
