using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using MINIKeyboard.Presentation;
using static MINIKeyboard.Views.Strings;

namespace MINIKeyboard.Views;

/// <summary>
/// Settings ▸ Keyboards: each keyboard's options — the keyboards connected before, and the one connected now. A keyboard
/// is told apart by what it tells (<see cref="KeyboardSettings"/>): two that tell the same share their options. Built
/// again when the keyboards or the one chosen change; otherwise its controls follow the options in place, so a switch
/// being flipped stays the one under the pointer.
/// </summary>
internal sealed class KeyboardsSection
{
    private readonly EditorModel editor;
    private readonly List<(KeyExtension Kind, ToggleSwitch Toggle, TextBlock Availability)> extensions = [];
    private ToggleSwitch? repeat;
    private RadioButtons? communication;
    private TextBlock? communicationStatus;
    private IReadOnlyList<KeyboardSettings> keyboards = [];

    /// <summary>Empty until the user picks one: then the one connected, or else the first.</summary>
    private string chosenId = "";

    /// <summary>What the section was built for: the keyboards' titles and the one shown.</summary>
    private string built = "\0";

    /// <summary>The ID of the keyboard shown.</summary>
    private string shownId = "";
    private bool updating;

    public KeyboardsSection(EditorModel editor)
    {
        this.editor = editor;
        Refresh();
    }

    public StackPanel Root { get; } = new() { Spacing = 4 };

    public void Refresh()
    {
        keyboards = editor.KeyboardSettings;
        var chosen = keyboards.FirstOrDefault(keyboard => keyboard.Id == chosenId)
            ?? keyboards.FirstOrDefault(keyboard => keyboard.IsConnected)
            ?? keyboards.FirstOrDefault();
        var shape = string.Join("\n", keyboards.Select(Names.KeyboardSettingsTitle)) + "\n\n" + chosen?.Id;
        updating = true;
        try
        {
            if (shape != built)
            {
                built = shape;
                Build(chosen);
            }
            if (chosen is not null)
                Update(chosen);
        }
        finally
        {
            updating = false;
        }
    }

    private void Build(KeyboardSettings? chosen)
    {
        // Controls of their own each time: one that held a control before may hold it still.
        Root.Children.Clear();
        extensions.Clear();
        (repeat, communication, communicationStatus) = (null, null, null);
        shownId = chosen?.Id ?? "";
        if (chosen is null)
        {
            Root.Children.Add(new SettingsCard
            {
                HeaderIcon = new FontIcon { Glyph = Glyphs.Keyboard },
                Header = T("Keyboards appear here once they have been connected."),
            });
            return;
        }
        var picker = new ComboBox { MinWidth = 200, MaxWidth = 460 };
        foreach (var keyboard in keyboards)
            picker.Items.Add(Names.KeyboardSettingsTitle(keyboard));
        picker.SelectedIndex = IndexOf(keyboards, chosen);
        picker.SelectionChanged += (_, _) =>
        {
            if (updating || picker.SelectedIndex < 0 || picker.SelectedIndex >= keyboards.Count)
                return;
            chosenId = keyboards[picker.SelectedIndex].Id;
            Refresh();
        };
        Root.Children.Add(new SettingsCard
        {
            HeaderIcon = new FontIcon { Glyph = Glyphs.Keyboard },
            Header = T("Keyboard"),
            Description = T("Keyboards appear here once they have been connected. Keyboards that report the same share their options."),
            Content = picker,
        });

        switch (chosen.Kind)
        {
            case KeyboardSettingsKind.K8890 k8890:
                // The 1189:8890's: the lighting workaround, and keys beyond its vendor tool — on, off or not there, by
                // what was seen to work on its report ID.
                var prevents = new ToggleSwitch();
                prevents.Toggled += (_, _) =>
                {
                    if (!updating)
                        editor.SetPreventsLightingKeyRepeat(prevents.IsOn, shownId);
                };
                repeat = prevents;
                Root.Children.Add(new SettingsCard
                {
                    HeaderIcon = new FontIcon { Glyph = Glyphs.Repeat },
                    Header = T("Prevent key repeat after changing the lighting"),
                    Description = T("After its lighting is saved, the 1189:8890 keyboard repeats a key's first stroke without end when the key is pressed (its maker's software does the same). With this on, the app sends one more save after the lighting to stop that; the keys stay as they were. Off, the app sends just what the maker's software sends."),
                    Content = prevents,
                });
                var beyond = new SettingsExpander
                {
                    HeaderIcon = new FontIcon { Glyph = Glyphs.Keyboard },
                    Header = T("Beyond the Maker’s Software"),
                    Description = T("The maker’s software doesn’t offer these. The app sends them in the keyboard’s own form; whether the keyboard acts on them is up to its firmware."),
                    IsExpanded = true,
                };
                foreach (var setting in k8890.Extensions)
                {
                    var toggle = new ToggleSwitch();
                    var kind = setting.Kind;
                    toggle.Toggled += (_, _) =>
                    {
                        if (!updating)
                            editor.SetExtension(kind, toggle.IsOn, shownId);
                    };
                    var availability = Ui.Caption("");
                    extensions.Add((kind, toggle, availability));
                    beyond.Items.Add(new SettingsCard
                    {
                        Header = Names.ExtensionTitle(kind),
                        Description = availability,
                        Content = toggle,
                    });
                }
                Root.Children.Add(beyond);
                break;
            case KeyboardSettingsKind.Identified:
                // How the app talks to a 884x keyboard that answers: by its type, or as the user picks.
                var radios = new RadioButtons();
                foreach (var choice in CommunicationChoices.All)
                {
                    var item = new StackPanel { Spacing = 2, Margin = new Thickness(0, 2, 0, 6) };
                    item.Children.Add(Ui.Text(Names.CommunicationTitle(choice)));
                    item.Children.Add(Ui.Caption(Names.CommunicationDetail(choice)));
                    radios.Items.Add(item);
                }
                radios.SelectionChanged += (_, _) =>
                {
                    if (updating || radios.SelectedIndex < 0)
                        return;
                    // Once the event is over: with changes not saved the choice waits for an answer and the one in use
                    // is shown again, and RadioButtons ignores an index set from inside its own event.
                    var (choice, id) = (CommunicationChoices.All[radios.SelectedIndex], shownId);
                    radios.DispatcherQueue.TryEnqueue(() => _ = editor.SetCommunicationAsync(choice, id));
                };
                communication = radios;
                communicationStatus = Ui.Caption("");
                var choices = new StackPanel { Spacing = 6 };
                choices.Children.Add(radios);
                choices.Children.Add(communicationStatus);
                var expander = new SettingsExpander
                {
                    HeaderIcon = new FontIcon { Glyph = Glyphs.Sync },
                    Header = T("Communication"),
                    Description = T("If keys don’t read or save right, try another. While the keyboard is connected, changing this reads it again."),
                    IsExpanded = true,
                };
                expander.Items.Add(new SettingsCard
                {
                    Content = choices,
                    ContentAlignment = ContentAlignment.Left,
                });
                Root.Children.Add(expander);
                break;
        }
    }

    /// <summary>The options of the keyboard shown, into its controls.</summary>
    private void Update(KeyboardSettings keyboard)
    {
        switch (keyboard.Kind)
        {
            case KeyboardSettingsKind.K8890 k8890:
                if (repeat is not null)
                    repeat.IsOn = k8890.PreventsLightingKeyRepeat;
                foreach (var (kind, toggle, availability) in extensions)
                {
                    if (k8890.Extensions.FirstOrDefault(setting => setting.Kind == kind) is not { } setting)
                        continue;
                    toggle.IsOn = setting.IsOn;
                    toggle.IsEnabled = setting.Availability != ExtensionState.Unavailable;
                    (availability.Text, availability.Style) = setting.Availability switch
                    {
                        ExtensionState.Tested => (
                            "✓ " + T("Tested with report ID %lld.", k8890.ReportId),
                            Styles.Get("SuccessCaptionTextStyle")),
                        ExtensionState.Untested => (
                            "⚠ " + T("Not tested with report ID %lld — it may not work.", k8890.ReportId),
                            Styles.Get("CautionCaptionTextStyle")),
                        _ => (
                            T("Report ID %lld: what to send for these keys isn’t known, so they can’t be added.",
                                k8890.ReportId),
                            Styles.Get("CaptionDimTextStyle")),
                    };
                }
                break;
            case KeyboardSettingsKind.Identified identified
                when communication is not null && communicationStatus is not null:
                var state = identified.Communication;
                communication.SelectedIndex = IndexOf(CommunicationChoices.All, state.Choice);
                communication.IsEnabled = editor.CanChangeCommunication;
                CommunicationRow.ShowStatus(communicationStatus, state);
                break;
        }
    }

    private static int IndexOf<T>(IReadOnlyList<T> list, T item)
    {
        for (var index = 0; index < list.Count; index++)
        {
            if (EqualityComparer<T>.Default.Equals(list[index], item))
                return index;
        }
        return -1;
    }
}

/// <summary>
/// Keyboard Information's communication line: automatic, legacy or standard — the same choice as Settings ▸ Keyboards.
/// Changing it reads the keyboard again.
/// </summary>
internal sealed class CommunicationRow
{
    private readonly EditorModel editor;
    private readonly ComboBox choices = new();
    private readonly TextBlock status = Ui.Caption("");
    private bool updating;

    public CommunicationRow(EditorModel editor, CommunicationState communication)
    {
        this.editor = editor;
        foreach (var choice in CommunicationChoices.All)
            choices.Items.Add(Names.CommunicationTitle(choice));
        Root.Children.Add(choices);
        Root.Children.Add(status);
        Update(communication);
        choices.SelectionChanged += (_, _) =>
        {
            if (updating || choices.SelectedIndex < 0)
                return;
            _ = editor.SetCommunicationAsync(CommunicationChoices.All[choices.SelectedIndex]);
        };
    }

    public StackPanel Root { get; } = new() { Spacing = 3 };

    public void Update(CommunicationState? communication)
    {
        if (communication is null)
            return;
        updating = true;
        choices.SelectedIndex = CommunicationChoices.All.ToList().IndexOf(communication.Choice);
        updating = false;
        choices.IsEnabled = editor.CanChangeCommunication;
        ShowStatus(status, communication);
    }

    /// <summary>What is in use and why, in orange when the keyboard answered neither way — nothing while not connected.</summary>
    public static void ShowStatus(TextBlock status, CommunicationState communication)
    {
        var text = Names.CommunicationStatus(communication);
        status.Text = text ?? "";
        status.Visibility = text is null ? Visibility.Collapsed : Visibility.Visible;
        status.Style = Styles.Get(communication.Settlement == CommunicationSettlement.Unanswered
            ? "CautionCaptionTextStyle"
            : "CaptionDimTextStyle");
    }
}
