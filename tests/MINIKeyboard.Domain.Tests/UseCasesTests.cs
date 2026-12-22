using MINIKeyboard.Domain.UseCases;

namespace MINIKeyboard.Domain.Tests;

public class UseCasesTests
{
    private static readonly ControlId Key1 = ControlId.Key(1);
    private static readonly CommandSet K8890 = new CommandSet.Packets(3);
    private static readonly CommandSet Standard = new CommandSet.Records(RecordFormat.Standard);
    private static readonly CommandSet Legacy = new CommandSet.Records(RecordFormat.Legacy);

    private static EditTarget Target(CommandSet commands, ControlId? control, int layer) =>
        new(new KeyboardCapabilities(commands), layer, control);

    private static EditTarget OnKey1(CommandSet commands) => Target(commands, Key1, 0);

    private static KeyAction Keys(params KeyStroke[] strokes) => new KeyAction.Keys(new KeyMacro([.. strokes]));

    private static KeyboardLayout Named(string id) => KeyboardLayout.Named(id)!;

    [Fact]
    public void PressesAddUp()
    {
        var configuration = new KeyboardConfiguration(3);
        var target = OnKey1(Standard);
        Assert.Equal(EditOutcome.Applied, new AppendStrokeUseCase().Execute(new KeyStroke(Modifiers.Super, 0x06), configuration, target));
        Assert.Equal(EditOutcome.Applied, new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x28), configuration, target));
        Assert.Equal(Keys(new KeyStroke(Modifiers.Super, 0x06), KeyStroke.OfKey(0x28)), configuration.Action(Key1, 0));
        Assert.True(configuration.IsChanged(Key1, 0));
        Assert.Null(configuration.Action(Key1, 1));
    }

    [Fact]
    public void NothingWithoutASelection()
    {
        var configuration = new KeyboardConfiguration(3);
        var target = Target(Standard, null, 0);
        Assert.Equal(EditOutcome.NeedsSelection, new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x04), configuration, target));
        Assert.False(configuration.HasUnsavedChanges);
    }

    /// <summary>
    /// Modifiers alone make a key a modifier key; a key pressed next takes them, as the vendor tools' modifier buttons
    /// work.
    /// </summary>
    [Fact]
    public void ModifiersAlone()
    {
        var configuration = new KeyboardConfiguration(3);
        var target = OnKey1(K8890);
        var append = new AppendStrokeUseCase();
        Assert.Equal(EditOutcome.Applied, append.Execute(new KeyStroke(Modifiers.Control, 0), configuration, target));
        Assert.Equal(Keys(new KeyStroke(Modifiers.Control, 0)), configuration.Action(Key1, 0));
        Assert.Equal(EditOutcome.Applied, append.Execute(new KeyStroke(Modifiers.Shift, 0x06), configuration, target));
        Assert.Equal(Keys(new KeyStroke(Modifiers.Control | Modifiers.Shift, 0x06)), configuration.Action(Key1, 0));
        Assert.Equal(EditOutcome.ModifiersOnlyAlone, append.Execute(new KeyStroke(Modifiers.Alt, 0), configuration, target));
    }

    /// <summary>A key the keyboard's vendor tool doesn't offer isn't added, pressed or set as a whole action.</summary>
    [Fact]
    public void AKeyTheKeyboardIsNotGivenStaysOut()
    {
        var configuration = new KeyboardConfiguration(3);
        var k8890 = OnKey1(K8890);
        Assert.Equal(EditOutcome.Unsupported, new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x68), configuration, k8890));
        Assert.Equal(EditOutcome.Unsupported, new SetActionUseCase().Execute(Keys(KeyStroke.OfKey(0x58)), configuration, k8890));
        Assert.False(configuration.HasUnsavedChanges);
        Assert.Equal(EditOutcome.Applied, new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x68), configuration, OnKey1(Standard)));
    }

    [Fact]
    public void AFullKeyTakesNoMore()
    {
        var configuration = new KeyboardConfiguration(3);
        var target = OnKey1(K8890);
        for (var press = 0; press < 5; press++)
            Assert.Equal(EditOutcome.Applied, new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x04), configuration, target));
        Assert.Equal(new EditOutcome.Full(5), new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x04), configuration, target));
    }

    [Fact]
    public void AMediaKeyReplacesPresses()
    {
        var configuration = new KeyboardConfiguration(3);
        var target = OnKey1(K8890);
        new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x04), configuration, target);
        Assert.Equal(EditOutcome.Applied, new SetActionUseCase().Execute(new KeyAction.Media(MediaKey.Mute), configuration, target));
        Assert.Equal(new KeyAction.Media(MediaKey.Mute), configuration.Action(Key1, 0));
        // The 8890 knows six media keys.
        Assert.Equal(EditOutcome.Unsupported, new SetActionUseCase().Execute(new KeyAction.Media(MediaKey.Calculator), configuration, target));
        // A key pressed now starts over.
        new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x05), configuration, target);
        Assert.Equal(Keys(KeyStroke.OfKey(0x05)), configuration.Action(Key1, 0));
    }

    [Fact]
    public void RemovingPresses()
    {
        var configuration = new KeyboardConfiguration(3);
        var target = OnKey1(Legacy);
        new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x04), configuration, target);
        new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x05), configuration, target);
        var remove = new RemoveLastStrokeUseCase();
        Assert.Equal(EditOutcome.Applied, remove.Execute(configuration, target));
        Assert.Equal(Keys(KeyStroke.OfKey(0x04)), configuration.Action(Key1, 0));
        Assert.Equal(EditOutcome.Applied, remove.Execute(configuration, target));
        Assert.Equal(KeyAction.Unassigned, configuration.Action(Key1, 0));
        Assert.Equal(EditOutcome.Unsupported, remove.Execute(configuration, target));
    }

    [Fact]
    public void Delays()
    {
        var configuration = new KeyboardConfiguration(3);
        var standard = OnKey1(Standard);
        new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x04), configuration, standard);
        new AppendStrokeUseCase().Execute(KeyStroke.OfKey(0x05), configuration, standard);
        Assert.Equal(EditOutcome.Applied, new SetPressDelayUseCase().Execute(1, 70000, configuration, standard));
        Assert.Equal(Keys(KeyStroke.OfKey(0x04), KeyStroke.OfKey(0x05).WithDelay(60000)), configuration.Action(Key1, 0));
        Assert.Equal(EditOutcome.Unsupported, new SetKeyDelayUseCase().Execute(100, configuration, standard));

        var legacy = OnKey1(Legacy);
        Assert.Equal(EditOutcome.Applied, new SetKeyDelayUseCase().Execute(9000, configuration, legacy));
        var keys = Assert.IsType<KeyAction.Keys>(configuration.Action(Key1, 0));
        Assert.Equal(6000u, keys.Macro.Delay);
        Assert.Equal(EditOutcome.Unsupported, new SetPressDelayUseCase().Execute(0, 5, configuration, OnKey1(K8890)));
    }

    [Fact]
    public void Clearing()
    {
        var configuration = new KeyboardConfiguration(3);
        Assert.Equal(EditOutcome.Applied, new ClearUseCase().Execute(configuration, OnKey1(Standard)));
        Assert.Equal(KeyAction.Unassigned, configuration.Action(Key1, 0));
        var layout = Named("6add1");
        new ClearUseCase().ExecuteAll(layout, configuration, 2);
        Assert.All(layout.Controls, control => Assert.Equal(KeyAction.Unassigned, configuration.Action(control, 2)));
        configuration.MarkSaved();
        Assert.False(configuration.HasUnsavedChanges);
    }

    [Fact]
    public void Lighting()
    {
        var configuration = new KeyboardConfiguration(3);
        var lighting = new SetLightingUseCase();
        var k8890 = OnKey1(K8890);
        Assert.Equal(EditOutcome.Applied, lighting.SetMode(2, configuration, k8890));
        Assert.Equal(new LayerLighting.ModeOnly(2), configuration.Lighting(0));
        Assert.Equal(EditOutcome.Unsupported, lighting.SetMode(3, configuration, k8890));

        var legacy = Target(Legacy, Key1, 1);
        Assert.Equal(EditOutcome.Applied, lighting.SetColor(LightColor.Red, configuration, legacy));
        Assert.Equal(EditOutcome.Applied, lighting.SetMode(4, configuration, legacy));
        Assert.Equal(new LayerLighting.ColorMode(LightColor.Red, 4), configuration.Lighting(1));

        var color = new KeyColor(1, 2, 3);
        var standard = Target(Standard, ControlId.Key(16), 2);
        Assert.Equal(EditOutcome.Applied, lighting.SetKeyColor(color, configuration, standard));
        var perKey = Assert.IsType<LayerLighting.PerKey>(configuration.Lighting(2));
        Assert.Equal(0, perKey.Mode);
        Assert.Equal(color, perKey.Colors[15]);
        var knob = Target(Standard, ControlId.Knob(1, KnobPart.Press), 2);
        Assert.Equal(new EditOutcome.NeedsColorKey(16), lighting.SetKeyColor(color, configuration, knob));
    }

    [Fact]
    public void ReadingReplacesWhatTheAppHad()
    {
        var configuration = new KeyboardConfiguration(3);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 0);
        configuration.ApplyRead(new Dictionary<ControlId, KeyAction> { [Key1] = new KeyAction.Mouse(MouseAction.LeftClick) }, 0);
        Assert.Equal(new KeyAction.Mouse(MouseAction.LeftClick), configuration.Action(Key1, 0));
        Assert.False(configuration.HasUnsavedChanges);
    }

    /// <summary>A keyboard that answers as told.</summary>
    private sealed class FakeDevice : IKeyboardDeviceRepository
    {
        public Queue<Func<KeyboardIdentity?>> Identities { get; } = new();

        /// <summary>What every layer reads as.</summary>
        public Dictionary<ControlId, KeyAction> Actions { get; set; } = [];

        /// <summary>By layer, the controls a read leaves unread.</summary>
        public Dictionary<int, EquatableArray<ControlId>> Unread { get; } = [];

        /// <summary>The controls no read asks for.</summary>
        public EquatableArray<ControlId> Outside { get; set; } = [];

        public KeyboardDeviceError? FailRead { get; set; }

        public KeyboardDeviceError? FailWrite { get; set; }

        public int Asked { get; private set; }

        /// <summary>Reads of actions and of lights.</summary>
        public int Reads { get; private set; }

        public List<KeyboardConfiguration> Writes { get; } = [];

        public LayerLighting LightingResult { get; set; } = new LayerLighting.PerKey(1, KeyColor.DefaultKeyColors);

        public Task<KeyboardIdentity?> AskIdentityAsync(CancellationToken cancellation = default)
        {
            Asked++;
            return Task.FromResult(Identities.TryDequeue(out var next) ? next() : null);
        }

        public Task<LayerRead> ReadActionsAsync(
            int layer, RecordFormat format, KeyboardLayout layout, CancellationToken cancellation = default)
        {
            Reads++;
            if (FailRead is { } error)
                throw new KeyboardDeviceException(error);
            var unread = Unread.GetValueOrDefault(layer);
            var actions = Actions
                .Where(pair => !unread.Contains(pair.Key) && !Outside.Contains(pair.Key))
                .ToDictionary();
            return Task.FromResult(new LayerRead(actions, unread, Outside));
        }

        /// <summary>The formats a read is answered in.</summary>
        public HashSet<RecordFormat> AnsweringFormats { get; set; } = [RecordFormat.Standard, RecordFormat.Legacy];

        /// <summary>The formats asked whether the keyboard answers, in order.</summary>
        public List<RecordFormat> Probes { get; } = [];

        /// <summary>The records that come where only part of a read is answered.</summary>
        public Dictionary<RecordFormat, int> PartialAnswers { get; set; } = [];

        public Task<ReadAnswer> ReadAnswerAsync(RecordFormat format, CancellationToken cancellation = default)
        {
            Probes.Add(format);
            if (FailRead is { } error and not KeyboardDeviceError.NoReply)
                throw new KeyboardDeviceException(error);
            if (PartialAnswers.TryGetValue(format, out var records))
                return Task.FromResult(new ReadAnswer(records, false));
            return Task.FromResult(AnsweringFormats.Contains(format) ? new ReadAnswer(24, true) : ReadAnswer.Nothing);
        }

        public KeyAction? StoredForm(KeyAction action, RecordFormat format) => action;

        public Task<LayerLighting> ReadLightingAsync(int layer, CancellationToken cancellation = default)
        {
            Reads++;
            return FailRead is { } error
                ? Task.FromException<LayerLighting>(new KeyboardDeviceException(error))
                : Task.FromResult(LightingResult);
        }

        public Task WriteAsync(
            KeyboardConfiguration configuration, CommandSet commands, KeyboardLayout layout,
            CancellationToken cancellation = default)
        {
            if (FailWrite is { } error)
                throw new KeyboardDeviceException(error);
            Writes.Add(configuration.Clone());
            return Task.CompletedTask;
        }
    }

    private static KeyboardIdentity? Throws(KeyboardDeviceError error) => throw new KeyboardDeviceException(error);

    private static ConnectedKeyboard K884xKeyboard() =>
        new(new UsbIdentity(0x1189, 0x8840), KeyboardFamily.K884x, 0, Channel.Hid, 3, 65, null);

    private static ConnectedKeyboard K8890Keyboard() =>
        new(KeyboardFamilies.K8890Usb, KeyboardFamily.K8890, 1, Channel.Hid, 3, 65, null);

    [Fact]
    public async Task The8890IsAskedNothing()
    {
        var device = new FakeDevice();
        var identification = await new IdentifyKeyboardUseCase(device).ExecuteAsync(K8890Keyboard(), TestContext.Current.CancellationToken);
        Assert.Equal(new CommandSet.Packets(3), identification.Commands);
        Assert.Equal(0, device.Asked);
    }

    [Fact]
    public async Task A884xKeyboardIsAskedUntilItAnswers()
    {
        var device = new FakeDevice();
        var identity = new KeyboardIdentity(6, 1, 10);
        device.Identities.Enqueue(() => Throws(new KeyboardDeviceError.InvalidReply()));
        device.Identities.Enqueue(() => null);
        device.Identities.Enqueue(() => identity);
        var identification = await new IdentifyKeyboardUseCase(device).ExecuteAsync(K884xKeyboard(), TestContext.Current.CancellationToken);
        Assert.Equal(new KeyboardIdentification(Standard, identity), identification);
        Assert.Equal(3, device.Asked);
    }

    [Fact]
    public async Task AKeyboardThatNeverAnswersTakesFeRecords()
    {
        var device = new FakeDevice();
        var identification = await new IdentifyKeyboardUseCase(device).ExecuteAsync(K884xKeyboard(), TestContext.Current.CancellationToken);
        Assert.Equal(new KeyboardIdentification(new CommandSet.Records(RecordFormat.Unidentified), null), identification);
        Assert.Equal(3, device.Asked);
    }

    private static async Task<(KeyboardIdentification Identification, List<RecordFormat> Probes)> IdentifyAsync(
        KeyboardIdentity identity, RecordFormat[] answering, RecordFormatChoice chosen = RecordFormatChoice.Automatic,
        Dictionary<RecordFormat, int>? partly = null)
    {
        var device = new FakeDevice { AnsweringFormats = [.. answering], PartialAnswers = partly ?? [] };
        device.Identities.Enqueue(() => identity);
        var options = new FakeOptions();
        var model = new KeyboardModel.Identified(K884xKeyboard().Usb, identity);
        options.Save(KeyboardOptions.Defaults(model) with { RecordFormat = chosen }, model);
        var identification = await new IdentifyKeyboardUseCase(device, options: options)
            .ExecuteAsync(K884xKeyboard(), TestContext.Current.CancellationToken);
        return (identification, device.Probes);
    }

    [Fact]
    public async Task AKnownTypeIsTalkedToByItsType()
    {
        var (identification, probes) = await IdentifyAsync(new KeyboardIdentity(6, 1, 10), []);
        Assert.Equal(Standard, identification.Commands);
        Assert.Equal(FormatSettlement.ByType, identification.Settlement);
        Assert.Empty(probes);
    }

    /// <summary>The 1189:8840 that answers 77 but reads and writes legacy records.</summary>
    [Fact]
    public async Task AnUntriedTypeIsAskedInTheOtherFormatToo()
    {
        var (identification, probes) = await IdentifyAsync(new KeyboardIdentity(3, 1, 77), [RecordFormat.Legacy]);
        Assert.Equal(Legacy, identification.Commands);
        Assert.Equal(FormatSettlement.Answered, identification.Settlement);
        Assert.Equal([RecordFormat.Standard, RecordFormat.Legacy], probes);
        Assert.False(identification.FormatMayBeWrong);
    }

    [Fact]
    public async Task AnUntriedTypeBelowTenIsAskedTheOtherWay()
    {
        var (identification, probes) = await IdentifyAsync(new KeyboardIdentity(3, 1, 5), [RecordFormat.Standard]);
        Assert.Equal(Standard, identification.Commands);
        Assert.Equal([RecordFormat.Legacy, RecordFormat.Standard], probes);
    }

    /// <summary>
    /// A standard firmware answers 15 of the 24 records of a legacy read: asked that first, it is asked the other way too.
    /// </summary>
    [Fact]
    public async Task APartAnswerDoesNotSettleTheFormat()
    {
        var (identification, probes) = await IdentifyAsync(
            new KeyboardIdentity(3, 1, 5), [RecordFormat.Standard], partly: new() { [RecordFormat.Legacy] = 15 });
        Assert.Equal(Standard, identification.Commands);
        Assert.Equal(FormatSettlement.Answered, identification.Settlement);
        Assert.Equal([RecordFormat.Legacy, RecordFormat.Standard], probes);
    }

    /// <summary>Answered in full, a format is settled without asking the other.</summary>
    [Fact]
    public async Task AWholeAnswerSettlesTheFormat()
    {
        var (identification, probes) = await IdentifyAsync(
            new KeyboardIdentity(3, 1, 5), [RecordFormat.Standard, RecordFormat.Legacy]);
        Assert.Equal(Legacy, identification.Commands);
        Assert.Equal([RecordFormat.Legacy], probes);
    }

    /// <summary>
    /// Answered in part both ways, the longer answer is taken, and the type's format when they are as long.
    /// </summary>
    [Fact]
    public async Task TheLongerOfTwoPartAnswersIsTaken()
    {
        var identity = new KeyboardIdentity(3, 1, 5);
        var (longer, probes) = await IdentifyAsync(
            identity, [], partly: new() { [RecordFormat.Legacy] = 15, [RecordFormat.Standard] = 18 });
        Assert.Equal(Standard, longer.Commands);
        Assert.Equal(FormatSettlement.Answered, longer.Settlement);
        Assert.Equal([RecordFormat.Legacy, RecordFormat.Standard], probes);
        var (even, _) = await IdentifyAsync(
            identity, [], partly: new() { [RecordFormat.Legacy] = 18, [RecordFormat.Standard] = 18 });
        Assert.Equal(Legacy, even.Commands);
        var (alone, _) = await IdentifyAsync(identity, [], partly: new() { [RecordFormat.Legacy] = 18 });
        Assert.Equal(Legacy, alone.Commands);
        Assert.Equal(FormatSettlement.Answered, alone.Settlement);
    }

    [Fact]
    public async Task AnUntriedTypeThatAnswersNeitherKeepsItsTypesFormat()
    {
        var (identification, probes) = await IdentifyAsync(new KeyboardIdentity(3, 1, 77), []);
        Assert.Equal(Standard, identification.Commands);
        Assert.Equal(FormatSettlement.Unanswered, identification.Settlement);
        Assert.True(identification.FormatMayBeWrong);
        Assert.Equal([RecordFormat.Standard, RecordFormat.Legacy], probes);
    }

    [Fact]
    public async Task TheUsersChoiceIsTaken()
    {
        var (identification, probes) = await IdentifyAsync(
            new KeyboardIdentity(6, 1, 10), [RecordFormat.Standard], RecordFormatChoice.Legacy);
        Assert.Equal(Legacy, identification.Commands);
        Assert.Equal(FormatSettlement.Chosen, identification.Settlement);
        Assert.True(identification.FormatMayBeWrong);
        Assert.Empty(probes);
    }

    [Fact]
    public async Task AWriteFailureEndsTheAsking()
    {
        var device = new FakeDevice();
        device.Identities.Enqueue(() => Throws(new KeyboardDeviceError.WriteFailed(1)));
        var exception = await Assert.ThrowsAsync<KeyboardDeviceException>(
            () => new IdentifyKeyboardUseCase(device).ExecuteAsync(K884xKeyboard(), TestContext.Current.CancellationToken));
        Assert.Equal(new KeyboardDeviceError.WriteFailed(1), exception.Error);
        Assert.Equal(1, device.Asked);
    }

    [Fact]
    public async Task ReadingTheStandardFormatReadsLightsToo()
    {
        var device = new FakeDevice { Actions = new() { [Key1] = new KeyAction.Media(MediaKey.Mute) } };
        var layout = Named("6add1");
        var read = new ReadKeyboardUseCase(device);
        var cancellation = TestContext.Current.CancellationToken;
        var outcome = await read.ExecuteAsync(new KeyboardConfiguration(3), new KeyboardCapabilities(Standard), layout, cancellation);
        Assert.Null(outcome.Error);
        Assert.Equal(new KeyAction.Media(MediaKey.Mute), outcome.Configuration.Action(Key1, 2));
        Assert.Equal(device.LightingResult, outcome.Configuration.Lighting(1));

        var legacy = await read.ExecuteAsync(new KeyboardConfiguration(3), new KeyboardCapabilities(Legacy), layout, cancellation);
        Assert.Null(legacy.Configuration.Lighting(0));

        var k8890 = await read.ExecuteAsync(new KeyboardConfiguration(3), new KeyboardCapabilities(K8890), layout, cancellation);
        Assert.Equal(new KeyboardDeviceError.Unsupported(), k8890.Error);
    }

    /// <summary>
    /// A layer whose answers stop short is read as far as they came, and reading goes on with the next layers; what
    /// didn't come is listed and stays as it was.
    /// </summary>
    [Fact]
    public async Task AShortLayerDoesntStopTheRead()
    {
        var key2 = ControlId.Key(2);
        var device = new FakeDevice
        {
            Actions = new() { [Key1] = new KeyAction.Media(MediaKey.Mute), [key2] = KeyAction.Unassigned },
        };
        device.Unread[0] = [key2];
        var configuration = new KeyboardConfiguration(3);
        configuration.Set(new KeyAction.Media(MediaKey.VolumeUp), key2, 0);
        var outcome = await new ReadKeyboardUseCase(device).ExecuteAsync(
            configuration, new KeyboardCapabilities(Legacy), Named("6add1"), TestContext.Current.CancellationToken);
        Assert.Null(outcome.Error);
        Assert.Equal([new LayerControls(0, [key2])], outcome.Unread);
        Assert.Equal(new KeyAction.Media(MediaKey.Mute), outcome.Configuration.Action(Key1, 0));
        Assert.Equal(new KeyAction.Media(MediaKey.VolumeUp), outcome.Configuration.Action(key2, 0));
        Assert.True(outcome.Configuration.IsChanged(key2, 0));
        Assert.Equal(KeyAction.Unassigned, outcome.Configuration.Action(key2, 2));
        Assert.Equal(3, device.Reads);

        device.Unread.Clear();
        var full = await new ReadKeyboardUseCase(device).ExecuteAsync(
            configuration, new KeyboardCapabilities(Legacy), Named("6add1"), TestContext.Current.CancellationToken);
        Assert.Empty(full.Unread);
    }

    [Fact]
    public async Task SavingMarksTheChangesSaved()
    {
        var device = new FakeDevice();
        var layout = Named("6add1");
        var capabilities = new KeyboardCapabilities(Standard);
        var save = new SaveKeyboardUseCase(device);
        var cancellation = TestContext.Current.CancellationToken;
        var configuration = new KeyboardConfiguration(3);
        Assert.Equal(new SaveOutcome.NothingToSave(), await save.ExecuteAsync(configuration, capabilities, layout, cancellation));
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 0);
        device.Actions[Key1] = new KeyAction.Media(MediaKey.Mute);
        var saved = Assert.IsType<SaveOutcome.Saved>(await save.ExecuteAsync(configuration, capabilities, layout, cancellation));
        Assert.Equal(SaveCheck.Matched, saved.Check);
        Assert.False(saved.Configuration.HasUnsavedChanges);
        Assert.Equal(new KeyAction.Media(MediaKey.Mute), saved.Configuration.Action(Key1, 0));
        Assert.Equal([configuration], device.Writes);
        // Only the layer with changes is read back.
        Assert.Equal(1, device.Reads);

        device.FailWrite = new KeyboardDeviceError.WriteFailed(7);
        var exception = await Assert.ThrowsAsync<KeyboardDeviceException>(
            () => save.ExecuteAsync(configuration, capabilities, layout, cancellation));
        Assert.Equal(new KeyboardDeviceError.WriteFailed(7), exception.Error);
    }

    /// <summary>
    /// What read back otherwise stays changed, with the value the app has; the rest is saved.
    /// </summary>
    [Fact]
    public async Task WhatReadsBackOtherwiseStaysUnsaved()
    {
        var key2 = ControlId.Key(2);
        var device = new FakeDevice
        {
            Actions = new()
            {
                [Key1] = new KeyAction.Media(MediaKey.Mute),
                [key2] = new KeyAction.Media(MediaKey.VolumeDown),
            },
        };
        var configuration = new KeyboardConfiguration(3);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 1);
        configuration.Set(new KeyAction.Media(MediaKey.VolumeUp), key2, 1);
        configuration.SetLighting(new LayerLighting.ColorMode(LightColor.Red, 2), 0);
        var outcome = await new SaveKeyboardUseCase(device).ExecuteAsync(
            configuration, new KeyboardCapabilities(Legacy), Named("6add1"), TestContext.Current.CancellationToken);
        var saved = Assert.IsType<SaveOutcome.Saved>(outcome);
        Assert.Equal(new SaveCheck.Differs([new LayerControls(1, [key2])], []), saved.Check);
        Assert.True(saved.Configuration.IsChanged(key2, 1));
        Assert.Equal(new KeyAction.Media(MediaKey.VolumeUp), saved.Configuration.Action(key2, 1));
        Assert.False(saved.Configuration.IsChanged(Key1, 1));
        // A legacy keyboard's lights don't read back.
        Assert.False(saved.Configuration.Layers[0].LightingChanged);
        Assert.Equal(1, device.Reads);

        // A control that doesn't read back at all differs too.
        device.Actions.Remove(key2);
        saved = Assert.IsType<SaveOutcome.Saved>(await new SaveKeyboardUseCase(device).ExecuteAsync(
            configuration, new KeyboardCapabilities(Legacy), Named("6add1"), TestContext.Current.CancellationToken));
        Assert.Equal(new SaveCheck.Differs([new LayerControls(1, [key2])], []), saved.Check);
    }

    /// <summary>A read-back that fails, or leaves a control written unread, can't tell — the save stands.</summary>
    [Fact]
    public async Task AReadBackThatFailsCantTell()
    {
        var device = new FakeDevice
        {
            Actions = new() { [Key1] = new KeyAction.Media(MediaKey.Mute) },
            FailRead = new KeyboardDeviceError.NoReply(),
        };
        var configuration = new KeyboardConfiguration(3);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 0);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 2);
        var save = new SaveKeyboardUseCase(device);
        var capabilities = new KeyboardCapabilities(Standard);
        var cancellation = TestContext.Current.CancellationToken;
        var saved = Assert.IsType<SaveOutcome.Saved>(
            await save.ExecuteAsync(configuration, capabilities, Named("6add1"), cancellation));
        Assert.Equal(SaveCheck.CouldNotCheck, saved.Check);
        Assert.False(saved.Configuration.HasUnsavedChanges);
        Assert.Equal(2, device.Reads);

        device.FailRead = null;
        device.Unread[2] = [Key1];
        saved = Assert.IsType<SaveOutcome.Saved>(
            await save.ExecuteAsync(configuration, capabilities, Named("6add1"), cancellation));
        Assert.Equal(SaveCheck.CouldNotCheck, saved.Check);
        Assert.False(saved.Configuration.HasUnsavedChanges);
    }

    /// <summary>The 8890 and keyboards that don't answer identification aren't read back.</summary>
    [Fact]
    public async Task KeyboardsThatDontReadBackArentChecked()
    {
        var device = new FakeDevice();
        var configuration = new KeyboardConfiguration(3);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 0);
        configuration.SetLighting(new LayerLighting.ModeOnly(1), 0);
        foreach (var commands in new[] { K8890, new CommandSet.Records(RecordFormat.Unidentified) })
        {
            var saved = Assert.IsType<SaveOutcome.Saved>(await new SaveKeyboardUseCase(device).ExecuteAsync(
                configuration, new KeyboardCapabilities(commands), Named("6add1"), TestContext.Current.CancellationToken));
            Assert.Equal(SaveCheck.NotChecked, saved.Check);
            Assert.False(saved.Configuration.HasUnsavedChanges);
        }
        Assert.Equal(0, device.Reads);
    }

    /// <summary>A standard keyboard's lights read back too: those that come back otherwise stay changed.</summary>
    [Fact]
    public async Task LightsThatReadBackOtherwiseStayUnsaved()
    {
        var device = new FakeDevice();
        var configuration = new KeyboardConfiguration(3);
        var written = new LayerLighting.PerKey(3, KeyColor.DefaultKeyColors);
        configuration.SetLighting(written, 1);
        var save = new SaveKeyboardUseCase(device);
        var capabilities = new KeyboardCapabilities(Standard);
        var cancellation = TestContext.Current.CancellationToken;
        var saved = Assert.IsType<SaveOutcome.Saved>(
            await save.ExecuteAsync(configuration, capabilities, Named("6add1"), cancellation));
        Assert.Equal(new SaveCheck.Differs([], [1]), saved.Check);
        Assert.True(saved.Configuration.Layers[1].LightingChanged);
        Assert.Equal(written, saved.Configuration.Lighting(1));
        Assert.Equal(1, device.Reads);

        device.LightingResult = written;
        saved = Assert.IsType<SaveOutcome.Saved>(
            await save.ExecuteAsync(configuration, capabilities, Named("6add1"), cancellation));
        Assert.Equal(SaveCheck.Matched, saved.Check);
        Assert.False(saved.Configuration.HasUnsavedChanges);
    }

    /// <summary>
    /// Where nothing written could be compared — a legacy keyboard's lights, a control the read doesn't ask for — the
    /// save matched; such a control is saved.
    /// </summary>
    [Fact]
    public async Task NothingComparedIsAMatch()
    {
        var device = new FakeDevice();
        var save = new SaveKeyboardUseCase(device);
        var capabilities = new KeyboardCapabilities(Legacy);
        var layout = Named("16add3");
        var cancellation = TestContext.Current.CancellationToken;
        var configuration = new KeyboardConfiguration(3);
        configuration.SetLighting(new LayerLighting.ColorMode(LightColor.Green, 1), 0);
        var saved = Assert.IsType<SaveOutcome.Saved>(await save.ExecuteAsync(configuration, capabilities, layout, cancellation));
        Assert.Equal(SaveCheck.Matched, saved.Check);
        Assert.Equal(0, device.Reads);

        var outside = ControlId.Knob(3, KnobPart.RotateRight);
        device.Outside = [outside];
        configuration = new KeyboardConfiguration(3);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), outside, 0);
        saved = Assert.IsType<SaveOutcome.Saved>(await save.ExecuteAsync(configuration, capabilities, layout, cancellation));
        Assert.Equal(SaveCheck.Matched, saved.Check);
        Assert.False(saved.Configuration.HasUnsavedChanges);
    }
}

internal sealed class FakeOptions : IKeyboardOptionsRepository
{
    public Dictionary<KeyboardModel, KeyboardOptions> Kept { get; } = [];

    public List<KeyboardModel> Known { get; } = [];

    public KeyboardOptions Options(KeyboardModel model) => Kept.GetValueOrDefault(model) ?? KeyboardOptions.Defaults(model);

    public void Save(KeyboardOptions options, KeyboardModel model) => Kept[model] = options;

    public IReadOnlyList<KeyboardModel> KnownModels() => Known;

    public void Remember(KeyboardModel model)
    {
        if (!Known.Contains(model))
            Known.Add(model);
    }
}

public class RearrangeTests
{
    private static readonly ControlId Key1 = ControlId.Key(1);
    private static readonly ControlId Key2 = ControlId.Key(2);
    private static readonly KeyboardCapabilities Capabilities = new(new CommandSet.Records(RecordFormat.Standard));

    [Fact]
    public void TwoKeysTradeActions()
    {
        var configuration = new KeyboardConfiguration(3);
        configuration.ApplyRead(
            new Dictionary<ControlId, KeyAction> { [Key1] = new KeyAction.Media(MediaKey.Mute), [Key2] = new KeyAction.Media(MediaKey.PlayPause) },
            1);
        var outcome = new RearrangeUseCase().Execute(
            new Dictionary<ControlId, ControlId> { [Key1] = Key2, [Key2] = Key1 }, configuration, 1, Capabilities);
        Assert.Equal(EditOutcome.Applied, outcome);
        Assert.Equal(new KeyAction.Media(MediaKey.PlayPause), configuration.Action(Key1, 1));
        Assert.Equal(new KeyAction.Media(MediaKey.Mute), configuration.Action(Key2, 1));
        Assert.True(configuration.IsChanged(Key1, 1) && configuration.IsChanged(Key2, 1));
    }

    [Fact]
    public void WhatIsntKnownMovesAsNothing()
    {
        var configuration = new KeyboardConfiguration(1);
        configuration.Set(new KeyAction.Media(MediaKey.Mute), Key1, 0);
        new RearrangeUseCase().Execute(
            new Dictionary<ControlId, ControlId> { [Key1] = Key2, [Key2] = Key1 }, configuration, 0, Capabilities);
        Assert.Equal(KeyAction.Unassigned, configuration.Action(Key1, 0));
        Assert.Equal(new KeyAction.Media(MediaKey.Mute), configuration.Action(Key2, 0));
        // Two keys the app knows nothing of stay as they are.
        var (key3, key4) = (ControlId.Key(3), ControlId.Key(4));
        new RearrangeUseCase().Execute(
            new Dictionary<ControlId, ControlId> { [key3] = key4, [key4] = key3 }, configuration, 0, Capabilities);
        Assert.Null(configuration.Action(key3, 0));
        Assert.False(configuration.IsChanged(key3, 0));
    }

    [Fact]
    public void MovesMustGiveEveryControlOneAction()
    {
        var configuration = new KeyboardConfiguration(1);
        Assert.Equal(
            EditOutcome.Unsupported,
            new RearrangeUseCase().Execute(new Dictionary<ControlId, ControlId> { [Key1] = Key2 }, configuration, 0, Capabilities));
        // The 8890 has no knob press-and-turn.
        var k8890 = new KeyboardCapabilities(new CommandSet.Packets(3));
        var knob = ControlId.Knob(1, KnobPart.PressRotateLeft);
        Assert.Equal(
            EditOutcome.Unsupported,
            new RearrangeUseCase().Execute(new Dictionary<ControlId, ControlId> { [Key1] = knob, [knob] = Key1 }, configuration, 0, k8890));
    }
}

public class OptionTests
{
    private static readonly UsbIdentity K8890Usb = KeyboardFamilies.K8890Usb;

    [Fact]
    public void ModelsAreKeptByWhatTheKeyboardTells()
    {
        var usb = new UsbIdentity(0x1189, 0x8840);
        KeyboardModel[] models =
        [
            new KeyboardModel.K8890(K8890Usb, 0),
            new KeyboardModel.Identified(usb, new KeyboardIdentity(3, 1, 77)),
            new KeyboardModel.Unidentified(usb),
        ];
        Assert.Equal(["1189:8890/r0", "1189:8840/3-1-77", "1189:8840"], models.Select(model => model.StorageKey));
        Assert.Equal(models, models.Select(model => KeyboardModel.Parse(model.StorageKey)));
        Assert.Null(KeyboardModel.Parse("nonsense"));
        Assert.Null(KeyboardModel.Parse("1189:8840/r"));
        Assert.Equal(
            new KeyboardModel.Unidentified(usb),
            KeyboardModel.Of(usb, new KeyboardIdentification(new CommandSet.Records(RecordFormat.Unidentified), null)));
        Assert.False(new KeyboardModel.Unidentified(usb).HasOptions);
    }

    [Fact]
    public void ModelsAreInTheSimulatorsOrder()
    {
        var usb = new UsbIdentity(0x1189, 0x8840);
        KeyboardModel[] ordered =
        [
            new KeyboardModel.Identified(usb, new KeyboardIdentity(3, 1, 77)),
            new KeyboardModel.Unidentified(usb),
            new KeyboardModel.K8890(K8890Usb, 3),
            new KeyboardModel.K8890(K8890Usb, 0),
            new KeyboardModel.K8890(K8890Usb, 2),
        ];
        Assert.Equal(ordered, ordered.Reverse().Order());
    }

    [Fact]
    public void The8890StartsWithWhatWasSeenToWork()
    {
        Assert.True(KeyboardOptions.Defaults(new KeyboardModel.K8890(K8890Usb, 3)).FunctionKeys);
        Assert.False(KeyboardOptions.Defaults(new KeyboardModel.K8890(K8890Usb, 0)).FunctionKeys);
        Assert.True(KeyboardOptions.Defaults(new KeyboardModel.K8890(K8890Usb, 3)).MediaKeys);
        Assert.False(KeyboardOptions.Defaults(new KeyboardModel.K8890(K8890Usb, 2)).MediaKeys);
        Assert.True(KeyboardOptions.Defaults(new KeyboardModel.K8890(K8890Usb, 2)).PreventsLightingKeyRepeat);
    }

    [Fact]
    public void The8890sExtensionsOpenKeys()
    {
        var plain = new KeyboardCapabilities(new CommandSet.Packets(3));
        Assert.False(plain.Takes(0x68));
        Assert.Equal(MediaKey.Basic, plain.MediaKeys);
        var opened = new KeyboardCapabilities(new CommandSet.Packets(3), [K8890Extension.FunctionKeys, K8890Extension.MediaKeys]);
        Assert.True(opened.Takes(0x68) && opened.Takes(0x73) && !opened.Takes(0x74));
        Assert.Equal(MediaKey.All, opened.MediaKeys);
        // Report ID 0 has codes for six media keys only; a 884x keyboard takes no extension.
        var zero = new KeyboardCapabilities(new CommandSet.Packets(0), [K8890Extension.FunctionKeys, K8890Extension.MediaKeys]);
        Assert.True(zero.Takes(0x68));
        Assert.Equal(MediaKey.Basic, zero.MediaKeys);
        Assert.True(new KeyboardCapabilities(new CommandSet.Records(RecordFormat.Legacy), [K8890Extension.MediaKeys]).Extensions.IsEmpty);
        var fromOptions = KeyboardCapabilities.Of(
            new CommandSet.Packets(3), KeyboardOptions.Defaults(new KeyboardModel.K8890(K8890Usb, 3)) with { MediaKeys = false });
        Assert.Equal([K8890Extension.FunctionKeys], fromOptions.Extensions);
    }

    [Fact]
    public void KnownKeyboardsAreListedInOrderWithOptions()
    {
        var repository = new FakeOptions();
        var usb = new UsbIdentity(0x1189, 0x8840);
        var useCase = new KeyboardOptionsUseCase(repository);
        useCase.Remember(new KeyboardModel.Unidentified(usb));
        useCase.Remember(new KeyboardModel.K8890(K8890Usb, 0));
        useCase.Remember(new KeyboardModel.Identified(usb, new KeyboardIdentity(3, 1, 77)));
        Assert.Equal(
            [new KeyboardModel.Identified(usb, new KeyboardIdentity(3, 1, 77)), new KeyboardModel.K8890(K8890Usb, 0)],
            useCase.KnownModels());
    }
}
