using MINIKeyboard.Views;

namespace MINIKeyboard;

/// <summary>
/// What this build adds from outside the repository: nothing. A build that adds something names a file of its own in
/// Brand.props (BrandComposition), which is compiled in place of this one — so what goes in is decided when the app is
/// built, and nothing is looked up by name.
/// </summary>
internal static class BrandComposition
{
    /// <summary>Settings from outside the repository, at the end of the Settings page — none here.</summary>
    public static IExtraSettings? ExtraSettings(ExtraSettingsContext context) => null;
}
