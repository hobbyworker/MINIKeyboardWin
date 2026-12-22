using MINIKeyboard.Domain;

namespace MINIKeyboard.Presentation.Tests;

/// <summary>
/// Each keyboard's options, the way of talking to it, dragging over the drawing and typing keys on the computer's
/// keyboard.
/// </summary>
public class ArrangingTests
{
    private static readonly UsbIdentity K8840Usb = new(0x1189, 0x8840);

    private static ConnectedKeyboard K8890() =>
        new(KeyboardFamilies.K8890Usb, KeyboardFamily.K8890, 1, Channel.Hid, 3, 65, null);

    private static ConnectedKeyboard K8840() => new(K8840Usb, KeyboardFamily.K884x, 0, Channel.Hid, 3, 65, null);

    private static KeyAction Media(MediaKey key) => new KeyAction.Media(key);

    /// <summary>A 6add1 standard keyboard, read.</summary>
    private static async Task<Fixture> StandardKeyboardAsync()
    {
        var fixture = await Fixture.CreateAsync(device =>
        {
            device.Identity = new KeyboardIdentity(6, 1, 10);
            device.Actions = new()
            {
                [ControlId.Key(1)] = Media(MediaKey.Mute),
                [ControlId.Key(2)] = Media(MediaKey.PlayPause),
                [ControlId.Key(3)] = Media(MediaKey.Stop),
                [ControlId.Key(4)] = Media(MediaKey.VolumeUp),
            };
        });
        await fixture.PlugAsync(K8840());
        Assert.True(fixture.Editor.IsReady && fixture.Device.Reads > 0);
        return fixture;
    }

    private static LayoutPoint Center(EditorModel editor, ControlRef control)
    {
        var rect = editor.Drawing!.Controls.Single(drawn => drawn.Control == control).Rect;
        return new LayoutPoint(rect.MidX, rect.MidY);
    }

    private static ControlDrawing Drawn(EditorModel editor, ControlRef control) =>
        editor.Drawing!.Controls.Single(drawn => drawn.Control == control);

    private static ActionCaption Caption(EditorModel editor, ControlRef control) => Drawn(editor, control).Caption;

    private static ActionCaption MediaCaption(MediaChoice choice) => new ActionCaption.Media(choice);

    [Fact]
    public async Task AKeyDraggedOntoAnotherTradesActions()
    {
        await using var fixture = await StandardKeyboardAsync();
        var editor = fixture.Editor;
        editor.DragBegan(Center(editor, ControlRef.Key(1)));
        editor.DragMoved(Center(editor, ControlRef.Key(2)));
        Assert.True(Drawn(editor, ControlRef.Key(2)).IsDropTarget);
        editor.DragEnded(Center(editor, ControlRef.Key(2)));
        Assert.Equal(MediaCaption(MediaChoice.PlayPause), Caption(editor, ControlRef.Key(1)));
        Assert.Equal(MediaCaption(MediaChoice.Mute), Caption(editor, ControlRef.Key(2)));
        Assert.Equal(ControlRef.Key(2), editor.SelectedControl);
        Assert.True(editor.HasUnsavedChanges);
    }

    [Fact]
    public async Task KeysChosenTogetherMoveTogether()
    {
        await using var fixture = await StandardKeyboardAsync();
        var editor = fixture.Editor;
        // 6add1 has three keys to a row: 1 2 3 over 4 5 6. A rectangle over 1 and 2.
        var (one, two) = (Center(editor, ControlRef.Key(1)), Center(editor, ControlRef.Key(2)));
        editor.DragBegan(new LayoutPoint(one.X, one.Y - 80));
        Assert.NotNull(editor.Drawing!.Marquee);
        editor.DragEnded(two);
        Assert.Equal(2, editor.GroupCount);
        Assert.Null(editor.SelectedControl);
        // Dragged one place right: 1 → 2, 2 → 3, and 3 fills the place 1 left.
        editor.DragBegan(one);
        editor.DragEnded(two);
        Assert.Equal(MediaCaption(MediaChoice.Stop), Caption(editor, ControlRef.Key(1)));
        Assert.Equal(MediaCaption(MediaChoice.Mute), Caption(editor, ControlRef.Key(2)));
        Assert.Equal(MediaCaption(MediaChoice.PlayPause), Caption(editor, ControlRef.Key(3)));
        Assert.Equal(2, editor.GroupCount);
        Assert.Equal(
            [ControlRef.Key(2), ControlRef.Key(3)],
            editor.Drawing!.Controls.Where(drawn => drawn.IsGrouped).Select(drawn => drawn.Control));
        // Key 3 onto key 4 would put key 2 left of the keys, onto nothing.
        editor.DragBegan(Center(editor, ControlRef.Key(3)));
        editor.DragMoved(Center(editor, ControlRef.Key(4)));
        Assert.DoesNotContain(editor.Drawing!.Controls, drawn => drawn.IsDropTarget);
        Assert.Equal(2, editor.Drawing!.Controls.Count(drawn => drawn.IsDragged));
        Assert.NotNull(editor.Drawing!.DragOffset);
        editor.DragEnded(Center(editor, ControlRef.Key(4)));
        Assert.Equal(MediaCaption(MediaChoice.Mute), Caption(editor, ControlRef.Key(2)));
        Assert.Equal(new Notice.CannotMoveThere(), editor.Notice);

        // Clearing clears every key chosen together.
        editor.ClearSelected();
        Assert.Equal(new ActionCaption.Nothing(), Caption(editor, ControlRef.Key(2)));
        Assert.Equal(new ActionCaption.Nothing(), Caption(editor, ControlRef.Key(3)));
        Assert.Equal(MediaCaption(MediaChoice.Stop), Caption(editor, ControlRef.Key(1)));
        // Clicking a key works on it alone.
        editor.Select(ControlRef.Key(1));
        Assert.Equal(0, editor.GroupCount);
    }

    [Fact]
    public async Task PrintScreenWithAltAndPauseWithCtrlAreTheKeysTheyAreAlone()
    {
        await using var fixture = await StandardKeyboardAsync();
        var editor = fixture.Editor;
        editor.SetTypingKeys(true);
        editor.Select(ControlRef.Key(5));
        editor.TypedKeyDown(0x37, true, 0x2C);
        var printScreen = Assert.IsType<ActionCaption.Presses>(Caption(editor, ControlRef.Key(5))).Text;
        editor.Select(ControlRef.Key(6));
        editor.TypedKeyDown(0x38, false, 0x12);
        editor.TypedKeyDown(0x54, false, 0x2C);
        editor.TypedKeyUp(0x38, false);
        Assert.Equal(new ActionCaption.Presses($"Alt+{printScreen}"), Caption(editor, ControlRef.Key(6)));
        editor.Select(ControlRef.Key(4));
        editor.TypedKeyDown(0x1D, false, 0x11);
        editor.TypedKeyDown(0x46, true, 0x03);
        editor.TypedKeyUp(0x1D, false);
        Assert.Equal(new ActionCaption.Presses("Ctrl+Pause"), Caption(editor, ControlRef.Key(4)));
    }

    [Fact]
    public async Task KeysTypedOnTheComputerGoToTheSelectedKey()
    {
        await using var fixture = await StandardKeyboardAsync();
        var editor = fixture.Editor;
        editor.Select(ControlRef.Key(5));
        // Not while typing is off.
        Assert.False(editor.TypedKeyDown(0x1E, false, 0x41));
        Assert.False(editor.HasUnsavedChanges);
        editor.SetTypingKeys(true);
        Assert.True(editor.IsTypingKeys);
        // Win (left) and C, then right Shift alone.
        Assert.True(editor.TypedKeyDown(0x5B, true, 0x5B));
        editor.TypedKeyDown(0x2E, false, 0x43);
        editor.TypedKeyUp(0x2E, false);
        editor.TypedKeyUp(0x5B, true);
        Assert.Equal(new ActionCaption.Presses("Win+C"), Caption(editor, ControlRef.Key(5)));
        editor.Select(ControlRef.Key(6));
        editor.TypedKeyDown(0x36, false, 0x10);
        editor.TypedKeyUp(0x36, false);
        Assert.Equal(new ActionCaption.Presses("RShift"), Caption(editor, ControlRef.Key(6)));
        // A key typed with no modifier does not stop a modifier pressed after it from counting alone.
        editor.Select(ControlRef.Key(4));
        editor.TypedKeyDown(0x1E, false, 0x41);
        editor.TypedKeyUp(0x1E, false);
        Assert.Equal(new ActionCaption.Presses("A"), Caption(editor, ControlRef.Key(4)));
        editor.Select(ControlRef.Key(3));
        editor.TypedKeyDown(0x1D, false, 0x11);
        editor.TypedKeyUp(0x1D, false);
        Assert.Equal(new ActionCaption.Presses("Ctrl"), Caption(editor, ControlRef.Key(3)));
        // Two modifiers and a key; the key is told by its place, the navigation keys by their extended flag.
        editor.Select(ControlRef.Key(2));
        editor.TypedKeyDown(0x1D, false, 0x11);
        editor.TypedKeyDown(0x2A, false, 0x10);
        editor.TypedKeyDown(0x1F, false, 0x53);
        editor.TypedKeyUp(0x2A, false);
        editor.TypedKeyUp(0x1D, false);
        editor.TypedKeyDown(0x47, true, 0x24);
        Assert.Equal(new ActionCaption.Presses("Ctrl+Shift+S Home"), Caption(editor, ControlRef.Key(2)));
        // Keypad = has no usage the keyboard takes.
        editor.TypedKeyDown(0x59, false, 0x92);
        Assert.Equal(new Notice.KeyNotTaken(), editor.Notice);
        // Pause and Num Lock share a scan code; the virtual key tells them apart.
        editor.Select(ControlRef.Key(1));
        editor.ClearSelected();
        editor.TypedKeyDown(0x45, false, 0x13);
        editor.TypedKeyDown(0x45, true, 0x90);
        Assert.Equal(new ActionCaption.Presses("Pause Num"), Caption(editor, ControlRef.Key(1)));

        editor.SetTypingKeys(false);
        Assert.False(editor.TypedKeyDown(0x1E, false, 0x41));
        // Typing ends with the Keys page.
        editor.SetTypingKeys(true);
        editor.SetTab(EditorTab.Media);
        Assert.False(editor.IsTypingKeys);
    }

    [Fact]
    public async Task The8890sExtensionsAreSetPerReportId()
    {
        await using var fixture = await Fixture.CreateAsync();
        await fixture.PlugAsync(K8890());
        var editor = fixture.Editor;
        editor.ChooseArrangement(6, 3, 1, 0);
        var model = new KeyboardModel.K8890(KeyboardFamilies.K8890Usb, 3);
        Assert.Equal([model], fixture.Options.Known);
        var settings = Assert.Single(editor.KeyboardSettings);
        var kind = Assert.IsType<KeyboardSettingsKind.K8890>(settings.Kind);
        Assert.Equal(3, kind.ReportId);
        Assert.True(kind.PreventsLightingKeyRepeat);
        Assert.Equal([ExtensionState.Tested, ExtensionState.Tested], kind.Extensions.Select(extension => extension.Availability));
        Assert.Equal([true, true], kind.Extensions.Select(extension => extension.IsOn));
        Assert.True(settings.IsConnected);
        Assert.Equal(21, editor.MediaChoices.Count);

        editor.SetExtension(KeyExtension.MediaKeys, false, settings.Id);
        editor.SetExtension(KeyExtension.FunctionKeys, false, settings.Id);
        Assert.Equal(6, editor.MediaChoices.Count);
        Assert.Empty(editor.MoreKeys);
        Assert.True(editor.PreventsLightingKeyRepeat);
        editor.SetPreventsLightingKeyRepeat(false, settings.Id);
        Assert.False(editor.PreventsLightingKeyRepeat);
        Assert.False(fixture.Options.Kept[model].MediaKeys);
        Assert.False(fixture.Options.Kept[model].PreventsLightingKeyRepeat);
    }

    /// <summary>Report ID 0 is told what to send for six media keys only: the rest can't be opened.</summary>
    [Fact]
    public async Task AnExtensionAReportIdCantTakeStaysOff()
    {
        await using var fixture = await Fixture.CreateAsync();
        await fixture.PlugAsync(new ConnectedKeyboard(
            KeyboardFamilies.K8890Usb, KeyboardFamily.K8890, 1, Channel.Hid, 0, 64, null));
        var editor = fixture.Editor;
        var settings = Assert.Single(editor.KeyboardSettings);
        var kind = Assert.IsType<KeyboardSettingsKind.K8890>(settings.Kind);
        Assert.Equal(
            [new ExtensionSetting(KeyExtension.FunctionKeys, false, ExtensionState.Untested),
                new ExtensionSetting(KeyExtension.MediaKeys, false, ExtensionState.Unavailable)],
            kind.Extensions);
        editor.SetExtension(KeyExtension.MediaKeys, true, settings.Id);
        editor.SetExtension(KeyExtension.FunctionKeys, true, settings.Id);
        Assert.Equal(6, editor.MediaChoices.Count);
        Assert.Equal(12, editor.MoreKeys.Count);
    }

    /// <summary>The 1189:8840 of issue #3: type 77, legacy records.</summary>
    [Fact]
    public async Task AnUntriedTypeIsReadInTheFormatItAnswers()
    {
        var identity = new KeyboardIdentity(3, 1, 77);
        await using var fixture = await Fixture.CreateAsync(device =>
        {
            device.Identity = identity;
            device.AnsweringFormats = [RecordFormat.Legacy];
        });
        await fixture.PlugAsync(K8840());
        var editor = fixture.Editor;
        var info = editor.KeyboardInfo!;
        Assert.Equal(new InfoCommands.Legacy(), info.Commands);
        Assert.Equal(
            new CommunicationState(CommunicationChoice.Automatic, CommunicationFormat.Legacy, CommunicationSettlement.Answered),
            info.Communication);
        Assert.Equal(new Notice.UntestedFirmware(77), editor.Notice);

        // Chosen in Keyboard Information: read again at once, in the standard records.
        var reads = fixture.Device.Reads;
        await editor.SetCommunicationAsync(CommunicationChoice.Standard);
        Assert.True(editor.IsReady && fixture.Device.Reads > reads);
        Assert.Equal(new InfoCommands.Standard(), editor.KeyboardInfo!.Commands);
        Assert.Equal(CommunicationSettlement.Chosen, editor.KeyboardInfo!.Communication!.Settlement);
        Assert.Equal(
            RecordFormatChoice.Standard, fixture.Options.Kept[new KeyboardModel.Identified(K8840Usb, identity)].RecordFormat);
    }

    [Fact]
    public async Task ChangingTheCommunicationAsksFirstWithChangesNotSaved()
    {
        await using var fixture = await StandardKeyboardAsync();
        var editor = fixture.Editor;
        editor.Select(ControlRef.Key(1));
        editor.Press(KeyUsage.Named(0x04)!.Value);
        await editor.SetCommunicationAsync(CommunicationChoice.Legacy);
        Assert.Equal(new KeyboardSwitch.Communication(CommunicationChoice.Legacy), editor.PendingSwitch);
        Assert.Equal(CommunicationChoice.Automatic, editor.KeyboardInfo!.Communication!.Choice);
        await editor.ConfirmSwitchAsync();
        Assert.True(editor.IsReady);
        Assert.Equal(new InfoCommands.Legacy(), editor.KeyboardInfo!.Commands);
        Assert.False(editor.HasUnsavedChanges);
    }

    [Fact]
    public async Task AReadThatFailsInAGuessedFormatPointsAtTheChoice()
    {
        await using var fixture = await Fixture.CreateAsync(device =>
        {
            device.Identity = new KeyboardIdentity(3, 1, 77);
            device.AnsweringFormats = [];
            device.FailRead = new KeyboardDeviceError.NoReply();
        });
        await fixture.PlugAsync(K8840());
        var editor = fixture.Editor;
        Assert.Equal(new Notice.ReadFailedTryOtherFormat(), editor.Notice);
        Assert.Equal(CommunicationSettlement.Unanswered, editor.KeyboardInfo!.Communication!.Settlement);
    }

    /// <summary>
    /// The 514C:8850 read in legacy records answers fewer than asked: in a chosen format that points at the choice, not
    /// at the controls left unread.
    /// </summary>
    [Fact]
    public async Task AShortReadInAChosenFormatPointsAtTheChoice()
    {
        await using var fixture = await StandardKeyboardAsync();
        var editor = fixture.Editor;
        fixture.Device.Unread = [ControlId.Key(6)];
        await editor.SetCommunicationAsync(CommunicationChoice.Legacy);
        Assert.Equal(new Notice.ReadFailedTryOtherFormat(), editor.Notice);
        Assert.Equal(CommunicationSettlement.Chosen, editor.KeyboardInfo!.Communication!.Settlement);

        // By the type again, the same short read is only that.
        await editor.SetCommunicationAsync(CommunicationChoice.Automatic);
        Assert.Equal(CommunicationSettlement.ByType, editor.KeyboardInfo!.Communication!.Settlement);
        await editor.ReadAsync();
        Assert.Equal(new Notice.ReadIncomplete(), editor.Notice);
    }

    /// <summary>
    /// Trying a setting on the simulator changes no real keyboard's: the simulated keyboard is listed apart, with options
    /// of its own that are never saved.
    /// </summary>
    [Fact]
    public async Task TheSimulatorsOptionsAreItsOwn()
    {
        var identity = new KeyboardIdentity(3, 1, 77);
        var model = new KeyboardModel.Identified(K8840Usb, identity);
        var simulated = SimulatedModel.All().Single(each => each.Id == "8890-3");
        await using var fixture = await Fixture.CreateAsync(
            device =>
            {
                device.Identity = identity;
                device.AnsweringFormats = [RecordFormat.Legacy];
            },
            setUpOptions: (options, sources) =>
            {
                options.Known.Add(model);
                sources.Current = new KeyboardSource.Simulated(simulated);
            });
        await fixture.PlugAsync(K8840());
        var editor = fixture.Editor;
        Assert.Equal([model.StorageKey, "simulator:" + model.StorageKey], editor.KeyboardSettings.Select(entry => entry.Id));
        Assert.Equal([false, true], editor.KeyboardSettings.Select(entry => entry.IsConnected));
        Assert.Equal([model], fixture.Options.Known);

        await editor.SetCommunicationAsync(CommunicationChoice.Standard);
        Assert.Equal(CommunicationSettlement.Chosen, editor.KeyboardInfo!.Communication!.Settlement);
        Assert.Equal(new InfoCommands.Standard(), editor.KeyboardInfo!.Commands);
        Assert.Empty(fixture.Options.Kept);
        var real = Assert.IsType<KeyboardSettingsKind.Identified>(editor.KeyboardSettings[0].Kind);
        Assert.Equal(CommunicationChoice.Automatic, real.Communication.Choice);
        // The real keyboard's own entry is set apart, and saved.
        await editor.SetCommunicationAsync(CommunicationChoice.Legacy, model.StorageKey);
        Assert.Equal(RecordFormatChoice.Legacy, fixture.Options.Kept[model].RecordFormat);
        Assert.Equal(new InfoCommands.Standard(), editor.KeyboardInfo!.Commands);
    }
}
