using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace MINIKeyboard.Views;

/// <summary>
/// Settings from outside this repository. Which a build has is decided when it is compiled (BrandComposition.cs); a
/// checkout has none, and the Settings page simply ends with About. They bring their own words, in the interface's
/// language.
/// </summary>
public interface IExtraSettings
{
    /// <summary>The sections for the end of the Settings page, after About — asked for once, when the page is made.</summary>
    IReadOnlyList<ExtraSettingsSection> Sections();

    /// <summary>
    /// A keyboard on USB took a save — the user got what they came for. What the build says then goes in
    /// <paramref name="note"/>'s bar, under the main window's header.
    /// </summary>
    void KeyboardSaved(ExtraNote note);

    /// <summary>
    /// A button of the build's right of Save, in the main window's command row — or none. <paramref name="openSections"/>
    /// opens Settings on the sections the build adds. Asked for once, when the window is made; the button shows or hides
    /// itself. The header sizes it like Save (<see cref="Header.AddAfterSave"/>) — its content stays centred.
    /// </summary>
    UIElement? HeaderButton(Action openSections) => null;
}

/// <summary>
/// Where a build may say something once a keyboard took a save: a bar under the main window's header — closed until the
/// build opens it — and a way to Settings, opened on the sections the build adds.
/// </summary>
public sealed record ExtraNote(InfoBar Bar, Action OpenSections);

/// <summary>
/// A section of the Settings page from outside the repository: its name, a card with its icon and a line on what it
/// is, then what it holds.
/// </summary>
/// <param name="Glyph">The card's icon: a Segoe Fluent Icons glyph.</param>
/// <param name="Intro">The card's line.</param>
public sealed record ExtraSettingsSection(string Title, string Glyph, string Intro, IReadOnlyList<UIElement> Content);

/// <summary>What settings from outside the repository are told about the app they are in.</summary>
/// <param name="Name">The app's name.</param>
/// <param name="Version">The app's version ("1.2.7").</param>
/// <param name="Language">The interface's language ("ko", "pt-BR") — the app's choice, not necessarily Windows'.</param>
/// <param name="Settings">Where they keep their own values.</param>
/// <param name="Window">The main window's handle, for the system's dialogs over it — zero before it is made.</param>
public sealed record ExtraSettingsContext(
    string Name, string Version, string Language, IExtraSettingsStore Settings, Func<nint> Window);

/// <summary>
/// The values settings from outside the repository keep for themselves — none of the app's own. A missing value means
/// "as at first".
/// </summary>
public interface IExtraSettingsStore
{
    string? GetString(string key);

    void SetString(string key, string value);

    bool? GetBool(string key);

    void SetBool(string key, bool value);

    int? GetInt(string key);

    void SetInt(string key, int value);

    void Remove(string key);
}
