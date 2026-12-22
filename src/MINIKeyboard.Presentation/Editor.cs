using MINIKeyboard.Domain;
using MINIKeyboard.Domain.UseCases;
using ActivityKind = MINIKeyboard.Presentation.Activity;

namespace MINIKeyboard.Presentation;

/// <summary>The use cases the editor works through, wired in by the composition root.</summary>
public sealed class EditorDependencies
{
    public required ObserveConnectionUseCase ObserveConnection { get; init; }

    public required RetryConnectionUseCase RetryConnection { get; init; }

    public required IdentifyKeyboardUseCase IdentifyKeyboard { get; init; }

    public required ResolveLayoutUseCase ResolveLayout { get; init; }

    public required ChooseLayoutUseCase ChooseLayout { get; init; }

    public required ReadKeyboardUseCase ReadKeyboard { get; init; }

    public required SaveKeyboardUseCase SaveKeyboard { get; init; }

    /// <summary>The simulator's switch.</summary>
    public KeyboardSourceUseCase? KeyboardSource { get; init; }

    /// <summary>The keyboards plugged in.</summary>
    public ObserveAttachedKeyboardsUseCase? ObserveAttachedKeyboards { get; init; }

    /// <summary>Choosing which of the keyboards plugged in is open.</summary>
    public SelectKeyboardUseCase? SelectKeyboard { get; init; }

    /// <summary>Each keyboard's options, and the keyboards connected before.</summary>
    public KeyboardOptionsUseCase? KeyboardOptions { get; init; }

    /// <summary>
    /// Told each time a keyboard on USB took a save — the user got what they came for. Not for the simulator's saves, a
    /// save the keyboard read back differently, one that couldn't be read back, or one that failed.
    /// </summary>
    public Action? KeyboardSaved { get; init; }

    /// <summary>
    /// The simulator's saves are told too — for trying what a build says after a few saves without a keyboard. Debug
    /// builds only (<c>MINIKEYBOARD_COUNT_SIMULATOR_SAVES=1</c>).
    /// </summary>
    public bool CountsSimulatorSaves { get; init; }
}

/// <summary>What the editor holds between the user's doings.</summary>
internal sealed class EditorState(KeyboardOptionsUseCase? keyboardOptions)
{
    public Activity? Activity { get; set; }

    public Notice? Notice { get; set; }

    public ulong NoticeSerial { get; set; }

    /// <summary>The layout sheet is up — on its own when a keyboard that can't say its shape needs one set.</summary>
    public bool IsChoosingLayout { get; set; }

    public EditorTab Tab { get; set; } = EditorTab.Keys;

    public int Layer { get; set; }

    public ConnectionState Connection { get; set; } = ConnectionState.Searching;

    /// <summary>
    /// Counts up each time the connection goes to another keyboard, or to none — so work that waited on the keyboard
    /// can tell, when it ends, whether it is still the one it started on. Two keyboards with the same USB ID compare
    /// equal; this tells them apart.
    /// </summary>
    public ulong ConnectionSerial { get; set; }

    /// <summary>A switch to another keyboard that waits for the user to agree to lose the changes not saved.</summary>
    public KeyboardSwitch? PendingSwitch { get; set; }

    public KeyboardIdentification? Identification { get; set; }

    public ResolvedLayout? ResolvedLayout { get; set; }

    public KeyboardConfiguration Configuration { get; set; } = new(3);

    public ControlId? Selection { get; set; }

    /// <summary>Modifiers picked for the next key.</summary>
    public Modifiers Held { get; set; } = Modifiers.None;

    /// <summary>The keyboard on USB, or a simulated one.</summary>
    public KeyboardSource KeyboardSource { get; set; } = KeyboardSource.Hardware;

    /// <summary>The keyboards on USB and the one open.</summary>
    public AttachedKeyboards Attached { get; set; } = AttachedKeyboards.None;

    /// <summary>
    /// Controls chosen together by dragging a rectangle over them — dragging one of them moves them all.
    /// </summary>
    public HashSet<ControlId> Group { get; set; } = [];

    /// <summary>A rectangle being dragged, or controls being moved.</summary>
    public CanvasDrag? Drag { get; set; }

    /// <summary>Keys typed on the computer's keyboard go to the selected key, as the Keys page's keys do.</summary>
    public bool IsTypingKeys { get; set; }

    /// <summary>The modifiers held down on the computer's keyboard now, while typing keys.</summary>
    public Modifiers TypedDown { get; set; } = Modifiers.None;

    /// <summary>The modifiers held on the computer's keyboard while typing keys, at most, since the first went down.</summary>
    public Modifiers TypedModifiers { get; set; } = Modifiers.None;

    /// <summary>Whether a key went down while <see cref="TypedModifiers"/> were held.</summary>
    public bool TypedKeyWhileHeld { get; set; }

    /// <summary>The keyboards connected before, whose options Settings lists.</summary>
    public IReadOnlyList<KeyboardModel> KnownModels { get; set; } = keyboardOptions?.KnownModels() ?? [];

    /// <summary>Each keyboard's options as last read or set.</summary>
    public Dictionary<KeyboardModel, KeyboardOptions> ModelOptions { get; } = [];

    /// <summary>What was set for simulated keyboards — kept while the app runs, never saved.</summary>
    public Dictionary<KeyboardModel, KeyboardOptions> SimulatorOptions { get; } = [];

    public KeyboardOptionsUseCase? OptionsUseCase => keyboardOptions;

    public ConnectedKeyboard? Keyboard => Connection.Keyboard;

    /// <summary>Which keyboard is connected, as its options know it — once it is identified.</summary>
    public KeyboardModel? CurrentModel =>
        Keyboard is { } keyboard && Identification is { } identification
            ? KeyboardModel.Of(keyboard.Usb, identification)
            : null;

    /// <summary>The connected keyboard's options — a simulated keyboard's own (<see cref="SimulatorOptions"/>).</summary>
    public KeyboardOptions? CurrentOptions => CurrentModel is { } model
        ? KeyboardSource.IsSimulated
            ? SimulatorOptions.GetValueOrDefault(model) ?? KeyboardOptions.Defaults(model)
            : OptionsFor(model)
        : null;

    /// <summary>The options kept for <paramref name="model"/>, or what it starts with.</summary>
    public KeyboardOptions OptionsFor(KeyboardModel model) =>
        ModelOptions.GetValueOrDefault(model) ?? keyboardOptions?.Options(model) ?? KeyboardOptions.Defaults(model);

    public KeyboardCapabilities? Capabilities =>
        Identification is { } identification ? KeyboardCapabilities.Of(identification.Commands, CurrentOptions) : null;

    /// <summary>Connected, identified and not busy.</summary>
    public bool IsReady => Keyboard is not null && Identification is not null && Activity is null;

    public int LayerCount => Capabilities?.LayerCount ?? 3;

    public IReadOnlyList<EditorTab> AvailableTabs()
    {
        if (Capabilities is not { } capabilities)
            return EditorTabs.All;
        return [.. EditorTabs.All.Where(tab => tab != EditorTab.Delay || capabilities.Delays is not DelaySupport.None)];
    }

    public bool ReadsBack => Capabilities is { Reading: not ReadSupport.Never };

    public KeyAction? Action(ControlId control) => Configuration.Action(control, Layer);

    public KeyAction? SelectedAction => Selection is { } control ? Action(control) : null;

    public LayerLighting? Lighting => Configuration.Lighting(Layer);

    /// <summary>The colour of a key on a keyboard that lights each key.</summary>
    public KeyColor? KeyColor(ControlId control)
    {
        if (Capabilities?.Lighting is not LightingSupport.PerKeyColor { Keys: var keys })
            return null;
        if (Lighting is not LayerLighting.PerKey { Colors: var colors })
            return null;
        return SetLightingUseCase.ColorIndex(control, keys) is { } index && index < colors.Count
            ? colors[index]
            : null;
    }

    public EditTarget? Target() =>
        Capabilities is { } capabilities ? new EditTarget(capabilities, Layer, Selection) : null;

    public void Show(Notice notice)
    {
        Notice = notice;
        NoticeSerial++;
    }

    /// <summary>Turns typing keys on or off, starting afresh with no modifier held.</summary>
    public void SetTypingKeys(bool isOn)
    {
        IsTypingKeys = isOn;
        TypedDown = Modifiers.None;
        TypedModifiers = Modifiers.None;
        TypedKeyWhileHeld = false;
    }

    public void Report(EditOutcome outcome)
    {
        switch (outcome)
        {
            case EditOutcome.NeedsSelectionOutcome:
                Show(new Notice.SelectControlFirst());
                break;
            case EditOutcome.UnsupportedOutcome:
                Show(new Notice.Unsupported());
                break;
            case EditOutcome.Full full:
                Show(new Notice.Full(full.Limit));
                break;
            case EditOutcome.ModifiersOnlyAloneOutcome:
                Show(new Notice.ModifiersOnlyAlone());
                break;
            case EditOutcome.NeedsColorKey needsColorKey:
                Show(new Notice.NeedsColorKey(needsColorKey.Keys));
                break;
        }
    }
}

/// <summary>
/// The main window's state and what the user does in it: the keyboard connected, its layout, the layer, key and page
/// shown, and the app's copy of the keyboard's configuration. The rules are the use cases'; this keeps the screen,
/// turns their outcomes into notices, and gives the views what they draw in the presentation's own types (see
/// <c>Screen.cs</c>).
/// </summary>
/// <remarks>
/// It lives on the interface's thread. Its work that waits returns a task that resumes there. It says when it changed
/// through <see cref="Changed"/>; the views read what they draw again.
/// </remarks>
public sealed partial class EditorModel(EditorDependencies dependencies)
{
    private static readonly AppendStrokeUseCase AppendStrokeRule = new();
    private static readonly RemoveLastStrokeUseCase RemoveLastStrokeRule = new();
    private static readonly SetActionUseCase SetActionRule = new();
    private static readonly SetPressDelayUseCase SetPressDelayRule = new();
    private static readonly SetKeyDelayUseCase SetKeyDelayRule = new();
    private static readonly ClearUseCase ClearRule = new();
    private static readonly SetLightingUseCase SetLightingRule = new();

    private static readonly RearrangeUseCase RearrangeRule = new();

    private readonly EditorState state = new(dependencies.KeyboardOptions);

    /// <summary>Raised after every change, once the change is done, so handlers can read it.</summary>
    public event EventHandler? Changed;

    /// <summary>Changes the state, then tells the listeners — after the change is done, so they can read it.</summary>
    private void Update(Action<EditorState> change)
    {
        change(state);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private T Update<T>(Func<EditorState, T> change)
    {
        var result = change(state);
        Changed?.Invoke(this, EventArgs.Empty);
        return result;
    }

    /// <summary>
    /// Follows the keyboard, and the keyboards plugged in, until <paramref name="cancellation"/> is cancelled; one that
    /// comes is identified at once.
    /// </summary>
    public async Task RunAsync(CancellationToken cancellation = default)
    {
        if (dependencies.KeyboardSource is { } source)
        {
            var current = source.Current;
            Update(state => state.KeyboardSource = current);
        }
        try
        {
            await Task.WhenAll(FollowConnectionAsync(cancellation), FollowAttachedKeyboardsAsync(cancellation));
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
        }
    }

    private async Task FollowConnectionAsync(CancellationToken cancellation)
    {
        await foreach (var connection in dependencies.ObserveConnection.Execute(cancellation))
            await ConnectionChangedAsync(connection);
    }

    private async Task FollowAttachedKeyboardsAsync(CancellationToken cancellation)
    {
        if (dependencies.ObserveAttachedKeyboards is not { } observe)
            return;
        await foreach (var keyboards in observe.Execute(cancellation))
            Update(state => state.Attached = keyboards);
    }

    // State the views read

    public Activity? Activity => state.Activity;

    public Notice? Notice => state.Notice;

    /// <summary>Counts up with each notice shown, so the one to take away can be told from a newer one.</summary>
    public ulong NoticeSerial => state.NoticeSerial;

    public bool IsChoosingLayout => state.IsChoosingLayout;

    /// <summary>Opens or closes the layout sheet — it opens only with a keyboard to choose for.</summary>
    public void SetChoosingLayout(bool choosing) =>
        Update(state => state.IsChoosingLayout = choosing && state.ResolvedLayout is not null && state.Keyboard is not null);

    public EditorTab Tab => state.Tab;

    /// <summary>Goes to the page <paramref name="tab"/>; typing keys ends with the Keys page.</summary>
    public void SetTab(EditorTab tab) => Update(state =>
    {
        if (tab != EditorTab.Keys && state.IsTypingKeys)
            state.SetTypingKeys(false);
        state.Tab = tab;
    });

    public int Layer => state.Layer;

    public void SetLayer(int layer) => Update(state => state.Layer = Math.Clamp(layer, 0, state.LayerCount - 1));

    public bool IsReady => state.IsReady;

    public int LayerCount => state.LayerCount;

    public IReadOnlyList<EditorTab> AvailableTabs => state.AvailableTabs();

    /// <summary>Whether the keyboard reads back at all — then the header has Read.</summary>
    public bool ReadsBack => state.ReadsBack;

    public bool CanRead => state.IsReady && state.ReadsBack;

    public bool HasUnsavedChanges => state.Configuration.HasUnsavedChanges;

    /// <summary>
    /// Whether another keyboard — on USB or simulated — can be chosen: not while a transfer is under way.
    /// </summary>
    public bool CanSwitchKeyboard => state.Activity is null;

    /// <summary>
    /// A switch the user asked for that would lose changes not saved, waiting for them to agree
    /// (<see cref="ConfirmSwitch"/>) or not (<see cref="CancelSwitch"/>); null when none waits.
    /// </summary>
    public KeyboardSwitch? PendingSwitch => state.PendingSwitch;

    // Connection

    private async Task ConnectionChangedAsync(ConnectionState connection)
    {
        var identify = Update(state =>
        {
            var previous = state.Keyboard;
            state.Connection = connection;
            if (state.Keyboard == previous)
                return false;
            state.ConnectionSerial++;
            state.PendingSwitch = null;
            state.Identification = null;
            state.Selection = null;
            state.Group = [];
            state.Drag = null;
            state.Held = Modifiers.None;
            state.SetTypingKeys(false);
            // A sheet for the keyboard that went goes with it; the next one asks again if it needs to.
            state.IsChoosingLayout = false;
            if (state.Keyboard is not { } keyboard)
                return false;
            if (keyboard.Usb != previous?.Usb)
                state.ResolvedLayout = null;
            return true;
        });
        if (identify)
            await IdentifyAsync();
    }

    public void RetryConnection() => dependencies.RetryConnection.Execute();

    /// <summary>
    /// Opens another of the keyboards plugged in. The connection reports "searching" first, as after re-plugging. Not
    /// while a transfer is under way; with changes not saved to the keyboard connected, once the user agrees
    /// (<see cref="PendingSwitch"/>).
    /// </summary>
    public void SelectKeyboard(string id)
    {
        if (dependencies.SelectKeyboard is null || !CanSwitchKeyboard || id == state.Attached.Selected)
            return;
        _ = SwitchAsync(new KeyboardSwitch.Keyboard(id));
    }

    /// <summary>Does the switch that waited, losing the changes not saved.</summary>
    public async Task ConfirmSwitchAsync()
    {
        if (state.PendingSwitch is not { } pending)
            return;
        Update(state => state.PendingSwitch = null);
        if (CanSwitchKeyboard)
            await PerformAsync(pending);
    }

    /// <summary>Forgets the switch that waited: the keyboard and its changes stay.</summary>
    public void CancelSwitch() => Update(state => state.PendingSwitch = null);

    /// <summary>
    /// Switches now — or, with changes not saved that the keyboard connected could still take, keeps the switch until
    /// the user says. Once the keyboard has gone, or none opened, its changes can't be saved anywhere: nothing to ask.
    /// </summary>
    private Task SwitchAsync(KeyboardSwitch next)
    {
        if (state.Configuration.HasUnsavedChanges && state.Keyboard is not null && state.Identification is not null)
        {
            Update(state => state.PendingSwitch = next);
            return Task.CompletedTask;
        }
        return PerformAsync(next);
    }

    private async Task PerformAsync(KeyboardSwitch next)
    {
        switch (next)
        {
            case KeyboardSwitch.Keyboard { Id: var id }:
                dependencies.SelectKeyboard?.Execute(id);
                break;
            case KeyboardSwitch.Simulator { Id: var id }
                when dependencies.KeyboardSource is { } keyboardSource && SourceNamed(id) is { } selected:
                keyboardSource.Select(selected);
                Update(state => state.KeyboardSource = selected);
                break;
            case KeyboardSwitch.Communication { Choice: var choice }:
                await ApplyCommunicationAsync(choice);
                break;
        }
    }

    /// <summary>
    /// Talks to the connected keyboard as <paramref name="choice"/> says from now on: identifies it again, which settles
    /// the format, and reads it in that.
    /// </summary>
    private async Task ApplyCommunicationAsync(CommunicationChoice choice)
    {
        if (state.CurrentModel is not KeyboardModel.Identified model || state.Activity is not null
            || state.CurrentOptions is not { } options)
        {
            return;
        }
        Update(state =>
        {
            SetCurrentOptions(state, model, options with { RecordFormat = choice.RecordFormat() });
            state.Identification = null;
            state.Selection = null;
            state.Group = [];
            state.Drag = null;
        });
        await IdentifyAsync();
    }

    /// <summary>Keeps <paramref name="options"/> for <paramref name="model"/>; the keyboard's capabilities follow at once.</summary>
    private static void SetOptions(EditorState state, KeyboardModel model, KeyboardOptions options)
    {
        state.OptionsUseCase?.Save(options, model);
        state.ModelOptions[model] = state.OptionsUseCase?.Options(model) ?? options;
    }

    /// <summary>
    /// Keeps <paramref name="options"/> for the connected keyboard, <paramref name="model"/> — for a simulated one, only
    /// while the app runs and apart from a real keyboard's, so trying a setting on the simulator changes no keyboard's.
    /// </summary>
    private static void SetCurrentOptions(EditorState state, KeyboardModel model, KeyboardOptions options)
    {
        if (state.KeyboardSource.IsSimulated)
            state.SimulatorOptions[model] = options;
        else
            SetOptions(state, model, options);
    }

    /// <summary>
    /// After work that began with the keyboard connected as <paramref name="serial"/>: when the connection has gone to
    /// another keyboard since, or to none, ends the work without what it brought, says the keyboard went, and
    /// identifies the keyboard connected now — its identification waited for the work. True when it had.
    /// </summary>
    private async Task<bool> KeyboardChangedAsync(ulong serial)
    {
        if (state.ConnectionSerial == serial)
            return false;
        Update(state =>
        {
            state.Activity = null;
            state.Show(new Notice.KeyboardGone());
        });
        await IdentifyAsync();
        return true;
    }

    /// <summary>
    /// Settles the keyboard's commands and layout, then reads it if it reads back on its own. A keyboard of a type the
    /// app wasn't tried with is said so after that, in place of what the read said.
    /// </summary>
    public async Task IdentifyAsync()
    {
        if (state.Keyboard is not { } keyboard || state.Identification is not null || state.Activity is not null)
            return;
        var serial = state.ConnectionSerial;
        Update(state => state.Activity = ActivityKind.Identifying);
        KeyboardIdentification? identified = null;
        try
        {
            var simulated = state.KeyboardSource.IsSimulated ? new SimulatorOptions(state.SimulatorOptions) : null;
            identified = await dependencies.IdentifyKeyboard.ExecuteAsync(keyboard, simulated);
        }
        catch (KeyboardDeviceException)
        {
        }
        if (await KeyboardChangedAsync(serial))
            return;
        if (identified is null)
        {
            Update(state =>
            {
                state.Activity = null;
                state.Show(new Notice.IdentifyFailed());
            });
            return;
        }
        var readNow = Update(state =>
        {
            state.Activity = null;
            state.Identification = identified;
            if (state.CurrentModel is { } model)
            {
                if (state.OptionsUseCase is { } options)
                    state.ModelOptions[model] = options.Options(model);
                if (!state.KeyboardSource.IsSimulated && model.HasOptions && !state.KnownModels.Contains(model))
                {
                    state.OptionsUseCase?.Remember(model);
                    state.KnownModels = state.OptionsUseCase?.KnownModels() ?? state.KnownModels;
                }
            }
            var capabilities = KeyboardCapabilities.Of(identified.Commands, state.CurrentOptions);
            var resolved = dependencies.ResolveLayout.Execute(keyboard, identified);
            state.IsChoosingLayout = resolved.NeedsChoice;
            state.ResolvedLayout = resolved;
            state.Configuration = new KeyboardConfiguration(capabilities.LayerCount);
            state.Layer = Math.Min(state.Layer, capabilities.LayerCount - 1);
            if (!state.AvailableTabs().Contains(state.Tab))
                state.Tab = EditorTab.Keys;
            return capabilities.Reading == ReadSupport.OnConnect;
        });
        var readFailed = readNow && await ReadAsync(announce: false) == false;
        // A read that failed in a format that may be wrong says where to change it, in place of this.
        if (state.ConnectionSerial == serial && identified.Identity is { IsKnownKind: false } identity
            && !(readFailed && identified.FormatMayBeWrong))
        {
            Update(state => state.Show(new Notice.UntestedFirmware(identity.Kind)));
        }
    }

    // Reading and saving

    public Task ReadAsync() => ReadAsync(announce: true);

    /// <summary>
    /// Whether the read went through — null when there was nothing to read or the keyboard changed. A read that came
    /// back short in a format that may be wrong didn't: what did come may be another format's records (a standard
    /// keyboard answers a legacy read with fewer records), so it says where to change the format.
    /// </summary>
    private async Task<bool?> ReadAsync(bool announce)
    {
        if (state.Capabilities is not { } capabilities || state.ResolvedLayout is not { } resolved)
            return null;
        if (!(state.IsReady && state.ReadsBack))
            return null;
        var serial = state.ConnectionSerial;
        var configuration = state.Configuration.Clone();
        Update(state => state.Activity = ActivityKind.Reading);
        var outcome = await dependencies.ReadKeyboard.ExecuteAsync(configuration, capabilities, resolved.Layout);
        if (await KeyboardChangedAsync(serial))
            return null;
        return Update(state =>
        {
            state.Activity = null;
            state.Configuration = outcome.Configuration;
            var formatMayBeWrong = state.Identification?.FormatMayBeWrong == true;
            if (outcome.Error is not null || (!outcome.Unread.IsEmpty && formatMayBeWrong))
            {
                state.Show(formatMayBeWrong ? new Notice.ReadFailedTryOtherFormat() : new Notice.ReadFailed());
                return false;
            }
            if (!outcome.Unread.IsEmpty)
                state.Show(new Notice.ReadIncomplete());
            else if (announce)
                state.Show(new Notice.ReadComplete());
            return true;
        });
    }

    public async Task SaveAsync()
    {
        if (state.Capabilities is not { } capabilities || state.ResolvedLayout is not { } resolved || !state.IsReady)
            return;
        var configuration = state.Configuration.Clone();
        if (!configuration.HasUnsavedChanges)
        {
            Update(state => state.Show(new Notice.NothingToSave()));
            return;
        }
        var serial = state.ConnectionSerial;
        Update(state => state.Activity = ActivityKind.Saving);
        SaveOutcome? outcome = null;
        KeyboardDeviceError? error = null;
        try
        {
            outcome = await dependencies.SaveKeyboard.ExecuteAsync(configuration, capabilities, resolved.Layout);
        }
        catch (KeyboardDeviceException exception)
        {
            error = exception.Error;
        }
        if (await KeyboardChangedAsync(serial))
            return;
        var taken = false;
        Update(state =>
        {
            state.Activity = null;
            switch (outcome, error)
            {
                case (SaveOutcome.Saved saved, _):
                    state.Configuration = saved.Configuration;
                    state.Show(saved.Check switch
                    {
                        SaveCheck.Differs => new Notice.SavedButDiffers(),
                        SaveCheck.CouldNotCheckCheck => new Notice.SavedUnchecked(),
                        _ => new Notice.Saved(state.KeyboardSource.IsSimulated),
                    });
                    taken = state.Notice is Notice.Saved shown
                        && (!shown.Simulated || dependencies.CountsSimulatorSaves);
                    break;
                case (SaveOutcome.NothingToSave, _):
                    state.Show(new Notice.NothingToSave());
                    break;
                case (_, KeyboardDeviceError.WriteFailed failed):
                    state.Show(new Notice.WriteFailed(failed.Code));
                    break;
                case (_, KeyboardDeviceError.Unsupported):
                    state.Show(new Notice.Unsupported());
                    break;
                default:
                    state.Show(new Notice.KeyboardGone());
                    break;
            }
        });
        if (taken)
            dependencies.KeyboardSaved?.Invoke();
    }

    // Layout

    /// <summary>The layout and rotation the user chose; on a keyboard that said its shape, only the rotation.</summary>
    private void ApplyLayout(KeyboardLayout layout, Rotation rotation) => Update(state =>
    {
        if (state.Keyboard is not { } keyboard || state.ResolvedLayout is not { } resolved)
            return;
        var chosen = dependencies.ChooseLayout.Execute(resolved, layout, rotation, keyboard.Usb);
        if (state.Selection is { } selection && !chosen.Layout.Has(selection))
            state.Selection = null;
        state.Group.IntersectWith(chosen.Layout.Controls);
        state.Drag = null;
        state.ResolvedLayout = chosen;
        state.IsChoosingLayout = false;
    });

    /// <summary>
    /// One of the cross-platform app's layouts by its name, or with null the keyboard's own — only turned.
    /// </summary>
    public void ChooseLayout(string? id, int quarterTurns)
    {
        var layout = (id is null ? null : KeyboardLayout.Named(id)) ?? state.ResolvedLayout?.Layout;
        if (layout is not null)
            ApplyLayout(layout, Rotations.FromQuarterTurns(quarterTurns));
    }

    /// <summary>An arrangement: keys, keys to a row, knobs.</summary>
    public void ChooseArrangement(byte keys, byte columns, byte knobs, int quarterTurns)
    {
        if (GridShape.Create(keys, columns, knobs) is { } shape)
            ApplyLayout(shape.Layout(), Rotations.FromQuarterTurns(quarterTurns));
    }

    /// <summary>
    /// Whether there is a layout to turn or change — the connected keyboard's. With none connected the last one is
    /// still drawn, dimmed, but there is nothing to change it on.
    /// </summary>
    public bool HasLayout => state.ResolvedLayout is not null && state.Keyboard is not null;

    public void Rotate()
    {
        if (state.ResolvedLayout is { } resolved)
            ApplyLayout(resolved.Layout, resolved.Rotation.Next());
    }

    // Editing

    public void Select(ControlRef control) => Update(state =>
    {
        if (!state.IsReady)
            return;
        state.Selection = control.Id;
        state.Group = [];
    });

    private void Edit(Func<KeyboardConfiguration, EditTarget, EditOutcome> change) => Update(state =>
    {
        if (!state.IsReady || state.Target() is not { } target)
            return;
        state.Report(change(state.Configuration, target));
    });

    /// <summary>A key, with the modifiers held for it.</summary>
    public void Press(KeyUsage key)
    {
        var stroke = new KeyStroke(state.Held, key.Usage);
        Edit((configuration, target) => AppendStrokeRule.Execute(stroke, configuration, target));
        Update(state => state.Held = Modifiers.None);
    }

    /// <summary>A shifted symbol: Shift and its key.</summary>
    public void PressShifted(KeyUsage key)
    {
        var stroke = new KeyStroke(state.Held | Modifiers.Shift, key.Usage);
        Edit((configuration, target) => AppendStrokeRule.Execute(stroke, configuration, target));
        Update(state => state.Held = Modifiers.None);
    }

    public void Toggle(ModifierKey modifier) => Update(state => state.Held ^= modifier.ToModifiers());

    /// <summary>The held modifiers alone, which makes the key a modifier key.</summary>
    public void AssignHeldModifiers()
    {
        var held = state.Held;
        if (held == Modifiers.None)
            return;
        Edit((configuration, target) => AppendStrokeRule.Execute(new KeyStroke(held, 0), configuration, target));
        Update(state => state.Held = Modifiers.None);
    }

    public void RemoveLastStroke() => Edit(RemoveLastStrokeRule.Execute);

    public void AssignMedia(MediaChoice media)
    {
        var action = new KeyAction.Media(media.Key());
        Edit((configuration, target) => SetActionRule.Execute(action, configuration, target));
    }

    public void AssignMouse(MouseChoice mouse)
    {
        var action = new KeyAction.Mouse(mouse.ToAction());
        Edit((configuration, target) => SetActionRule.Execute(action, configuration, target));
    }

    public void SetDelay(int press, uint milliseconds) =>
        Edit((configuration, target) => SetPressDelayRule.Execute(press, milliseconds, configuration, target));

    public void SetKeyDelay(uint milliseconds) =>
        Edit((configuration, target) => SetKeyDelayRule.Execute(milliseconds, configuration, target));

    /// <summary>The selected key — or the keys chosen together.</summary>
    public void ClearSelected()
    {
        if (state.Group.Count == 0)
        {
            Edit(ClearRule.Execute);
            return;
        }
        Update(state =>
        {
            if (!state.IsReady || state.Capabilities is not { } capabilities)
                return;
            foreach (var control in state.Group.Order())
                state.Report(ClearRule.Execute(state.Configuration, new EditTarget(capabilities, state.Layer, control)));
        });
    }

    public void ClearLayer()
    {
        if (state.ResolvedLayout is not { } resolved)
            return;
        var layout = resolved.Layout;
        Edit((configuration, target) => ClearRule.ExecuteAll(layout, configuration, target.Layer));
    }

    public void SetLightingMode(byte mode) =>
        Edit((configuration, target) => SetLightingRule.SetMode(mode, configuration, target));

    public void SetLightColor(LedColor color) =>
        Edit((configuration, target) => SetLightingRule.SetColor(color.ToLightColor(), configuration, target));

    public void SetKeyColor(Rgb color) =>
        Edit((configuration, target) => SetLightingRule.SetKeyColor(color.ToKeyColor(), configuration, target));

    // Simulator

    public bool CanSelectSource => dependencies.KeyboardSource is not null;

    /// <summary>Every keyboard the simulator plays, when it is wired in.</summary>
    public IReadOnlyList<SimulatorChoice> SimulatorChoices =>
        dependencies.KeyboardSource is null ? [] : [.. SimulatedModel.All().Select(SimulatorChoice.Of)];

    /// <summary>The simulated keyboard in use, or null for the keyboard on USB.</summary>
    public string? ActiveSimulatorId =>
        state.KeyboardSource is KeyboardSource.Simulated { Model: var model } ? model.Id : null;

    /// <summary>
    /// Switches to a simulated keyboard, or with null to the keyboard on USB. The switch reports "searching" first, so
    /// the window starts over as after re-plugging. Not while a transfer is under way; with changes not saved to the
    /// keyboard connected, once the user agrees (<see cref="PendingSwitch"/>).
    /// </summary>
    public void SelectSimulator(string? id)
    {
        if (dependencies.KeyboardSource is null || !CanSwitchKeyboard)
            return;
        if (SourceNamed(id) is not { } selected || selected == state.KeyboardSource)
            return;
        _ = SwitchAsync(new KeyboardSwitch.Simulator(id));
    }

    /// <summary>The simulated keyboard <paramref name="id"/> names, or with null the keyboard on USB.</summary>
    private static KeyboardSource? SourceNamed(string? id)
    {
        if (id is null)
            return KeyboardSource.Hardware;
        return SimulatedModel.All().FirstOrDefault(model => model.Id == id) is { } model
            ? new KeyboardSource.Simulated(model)
            : null;
    }

    // Notices

    public void DismissNotice() => Update(state => state.Notice = null);

    /// <summary>Takes the notice away when it is still the one shown as <paramref name="serial"/>.</summary>
    public void ExpireNotice(ulong serial)
    {
        if (state.NoticeSerial == serial && state.Notice is not null)
            DismissNotice();
    }

    public override string ToString() =>
        $"EditorModel {{ Connection = {state.Connection}, Activity = {state.Activity}, Layer = {state.Layer} }}";
}
