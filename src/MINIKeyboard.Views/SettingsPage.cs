using System.Diagnostics;
using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using MINIKeyboard.Presentation;
using static MINIKeyboard.Views.Strings;

namespace MINIKeyboard.Views;

/// <summary>
/// Settings, as a page of the main window — the way the Windows 11 apps (Photos, Notepad, the Store) lay theirs out and
/// Windows' guidelines for app settings ask: a page that fills the window, a title, sections under BodyStrong headings,
/// and a card for each setting with its icon, name, a line on what it does, and its control on the right. The app's
/// updates (in a build that has them), each keyboard's options, the interface's language and light or dark, whatever the
/// build adds from outside the repository — each folded into one card — and About last.
/// </summary>
internal sealed class SettingsPage
{
    /// <summary>How wide the page grows in a wide window.</summary>
    private const double PageMaxWidth = 1000;

    private readonly ScrollViewer scroller = new() { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
    private readonly SettingsExpander about;
    private readonly List<SettingsExpander> folds = [];
    private readonly KeyboardsSection keyboards;

    /// <param name="hasUpdates">A build with updates of its own: the App section, for whether it looks by itself.</param>
    /// <param name="showLicenses">Opens the licenses of the software the app comes with.</param>
    /// <param name="extras">Sections from outside the repository, before About — none in a build without them.</param>
    public SettingsPage(
        InterfaceSettings settings, EditorModel editor, AppInfo info, Action<Appearance> applyAppearance,
        bool hasUpdates, Action showLicenses, IReadOnlyList<ExtraSettingsSection> extras)
    {
        var choices = settings.Choices;
        var page = new StackPanel
        {
            Spacing = 4,
            MaxWidth = PageMaxWidth,
            Margin = new Thickness(36, 8, 36, 36),
        };
        // The page's width comes from the window's, not from what is on it: the scroll viewer centers content narrower
        // than itself by the width the content asks for, so a page whose longest line changed — another keyboard
        // chosen, a list opened — moved sideways and ran past the right edge.
        scroller.SizeChanged += (_, args) =>
            page.Width = Math.Clamp(args.NewSize.Width - page.Margin.Left - page.Margin.Right, 0, PageMaxWidth);
        page.Children.Add(new TextBlock
        {
            Text = T("Settings"),
            // The size of Windows' Settings page titles.
            Style = Styles.Get("TitleTextBlockStyle"),
            Margin = new Thickness(0, 0, 0, 12),
        });

        if (hasUpdates)
        {
            page.Children.Add(SectionHeader(T("App")));
            var automatic = new ToggleSwitch { IsOn = choices.CheckForUpdates };
            automatic.Toggled += (_, _) => settings.Update(current => current with { CheckForUpdates = automatic.IsOn });
            page.Children.Add(Card(Glyphs.Sync, T("Check for updates automatically"), null, automatic));
        }

        // Each keyboard's options: what the app sends it, and how it talks to it.
        page.Children.Add(SectionHeader(T("Keyboards")));
        keyboards = new KeyboardsSection(editor);
        page.Children.Add(keyboards.Root);

        // The interface.
        page.Children.Add(SectionHeader(T("Language & Appearance")));
        var language = new ComboBox { MinWidth = 200 };
        language.Items.Add(T("Follow System"));
        foreach (var (_, name) in InterfaceSettings.Languages)
            language.Items.Add(name);
        language.SelectedIndex = InterfaceSettings.Languages.ToList().FindIndex(entry => entry.Code == choices.Language) + 1;
        page.Children.Add(Card(
            Glyphs.Globe,
            T("Language"),
            T("The base language is English. You can follow the system language or choose one yourself."),
            language));

        var appearance = new ComboBox { MinWidth = 200 };
        appearance.Items.Add(T("Follow System"));
        appearance.Items.Add(T("Light"));
        appearance.Items.Add(T("Dark"));
        appearance.SelectedIndex = (int)choices.Appearance;
        page.Children.Add(Card(Glyphs.Palette, T("Appearance"), null, appearance));

        // The language is read once, at launch.
        var relaunch = new InfoBar
        {
            Title = T("Language Changed"),
            Message = T("%@ needs to relaunch to apply the change.", info.Name),
            Severity = InfoBarSeverity.Informational,
            IsOpen = false,
        };
        var relaunchNow = new Button { Content = T("Relaunch Now") };
        relaunchNow.Click += (_, _) => Relaunch();
        relaunch.ActionButton = relaunchNow;
        page.Children.Add(relaunch);

        language.SelectionChanged += (_, _) =>
        {
            var index = language.SelectedIndex;
            var code = index <= 0 ? null : InterfaceSettings.Languages[index - 1].Code;
            settings.Update(current => current with { Language = code });
            relaunch.IsOpen = true;
        };
        appearance.SelectionChanged += (_, _) =>
        {
            var chosen = (Appearance)Math.Max(0, appearance.SelectedIndex);
            settings.Update(current => current with { Appearance = chosen });
            applyAppearance(chosen);
        };

        // From outside the repository: each under its heading, folded into one card that says what it is — so Settings
        // fits one screen — and opening where it is. Its line reads the page's way: it may start with the app's Latin
        // name, which would turn an Arabic line around.
        foreach (var extra in extras)
        {
            page.Children.Add(SectionHeader(extra.Title));
            var held = new StackPanel { Margin = new Thickness(16, 0, 16, 16) };
            foreach (var element in extra.Content)
                held.Children.Add(element);
            var fold = new SettingsExpander
            {
                HeaderIcon = new FontIcon { Glyph = extra.Glyph },
                Header = Ui.Text(extra.Intro, wrap: true),
                ItemsFooter = held,
            };
            folds.Add(fold);
            page.Children.Add(fold);
        }

        // About, last as Windows' guidelines for app settings have it, and as the Store shows it: the app on a card
        // that opens to its links.
        page.Children.Add(SectionHeader(T("About")));
        about = new SettingsExpander
        {
            Header = info.Name,
            Description = info.Copyright is { } copyright ? $"{copyright} · MIT License" : "MIT License",
            Content = new TextBlock { Text = info.Version, Style = Styles.Get("DimTextStyle") },
        };
        if (info.IconPath is { } icon)
            about.HeaderIcon = new ImageIcon { Source = new BitmapImage(new Uri(icon)) };
        if (Link(T("Website"), info.Website) is { } website)
            about.Items.Add(website);
        if (Link(T("Report an Issue"), info.IssueUrl) is { } issues)
            about.Items.Add(issues);
        if (info.Licenses is { Count: > 0 })
        {
            var licenses = new SettingsCard
            {
                Header = T("Included Software"),
                IsClickEnabled = true,
                ActionIcon = Forward(),
            };
            licenses.Click += (_, _) => showLicenses();
            about.Items.Add(licenses);
        }
        page.Children.Add(about);

        scroller.Content = page;
    }

    public UIElement Root => scroller;

    /// <summary>The keyboards' options as they are now.</summary>
    public void Refresh() => keyboards.Refresh();

#if DEBUG
    /// <summary>For the debug screenshots: to the end of the page.</summary>
    public void RevealEnd()
    {
        scroller.UpdateLayout();
        scroller.ChangeView(null, scroller.ScrollableHeight, null, disableAnimation: true);
    }
#endif

    /// <summary>
    /// The sections from outside opened, the first one at the top — where the build's own note (its thank-you note)
    /// leads, and for the debug screenshots.
    /// </summary>
    public void OpenExtras()
    {
        foreach (var fold in folds)
            fold.IsExpanded = true;
        scroller.UpdateLayout();
        if (folds.FirstOrDefault() is { } first)
            first.StartBringIntoView(new BringIntoViewOptions { VerticalAlignmentRatio = 0, AnimationDesired = false });
    }

    /// <summary>To the top; with <paramref name="toAbout"/>, About opened and in view.</summary>
    public void Reveal(bool toAbout)
    {
        if (toAbout)
        {
            about.IsExpanded = true;
            about.StartBringIntoView();
        }
        else
        {
            scroller.ChangeView(null, 0, null, disableAnimation: true);
        }
    }

    private static TextBlock SectionHeader(string title) => new()
    {
        Text = title,
        Style = Styles.Get("BodyStrongTextBlockStyle"),
        Margin = new Thickness(1, 24, 0, 6),
    };

    /// <summary>
    /// A card's chevron to what it opens, pointing the way the text reads — to the left in Arabic (the card's own
    /// doesn't turn).
    /// </summary>
    private static FontIcon Forward() => new() { Glyph = Glyphs.ChevronForward, MirroredWhenRightToLeft = true };

    private static SettingsCard Card(string glyph, string title, string? description, FrameworkElement control)
    {
        var card = new SettingsCard { HeaderIcon = new FontIcon { Glyph = glyph }, Header = title, Content = control };
        if (description is not null)
            card.Description = description;
        return card;
    }

    private static SettingsCard? Link(string title, string? url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri))
            return null;
        return new SettingsCard
        {
            Header = title,
            Content = new HyperlinkButton { Content = uri.Host + uri.AbsolutePath.TrimEnd('/'), NavigateUri = uri },
        };
    }

    /// <summary>A new instance first, then this one goes.</summary>
    private static void Relaunch()
    {
        if (Environment.ProcessPath is not { } executable)
            return;
        try
        {
            Process.Start(new ProcessStartInfo(executable) { UseShellExecute = false });
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception or IOException)
        {
            return;
        }
        Application.Current.Exit();
    }
}
