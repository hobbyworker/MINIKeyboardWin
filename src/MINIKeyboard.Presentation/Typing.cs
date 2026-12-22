using MINIKeyboard.Domain;

namespace MINIKeyboard.Presentation;

// Keys typed on the computer's keyboard while typing keys is on: each key, with the modifiers held, is added to the
// selected key as the Keys page's keys add it. Modifiers pressed and let go with no key make the key a modifier key.
// Keys are told by their place (the scan code), as the macro keyboard sends them, whatever the layout calls them.
public sealed partial class EditorModel
{
    /// <summary>Whether keys typed on the computer's keyboard go to the selected key.</summary>
    public bool IsTypingKeys => state.IsTypingKeys;

    /// <summary>Turns typing keys on or off.</summary>
    public void SetTypingKeys(bool isOn) => Update(state => state.SetTypingKeys(isOn));

    /// <summary>
    /// Forgets the modifiers held — when the window lost the keyboard and their release won't come.
    /// </summary>
    public void ResetTypedModifiers() => Update(state =>
    {
        state.TypedDown = Modifiers.None;
        state.TypedModifiers = Modifiers.None;
        state.TypedKeyWhileHeld = false;
    });

    /// <summary>
    /// A key went down — not a repeat of one held. Returns whether it was taken for the selected key, so the window
    /// keeps it from doing anything else.
    /// </summary>
    /// <param name="scanCode">Its scan code, as Windows reports it.</param>
    /// <param name="isExtended">Whether it is one of the keys whose scan code comes after <c>E0</c>.</param>
    /// <param name="virtualKey">Its virtual key, which tells Pause from Num Lock.</param>
    public bool TypedKeyDown(uint scanCode, bool isExtended, int virtualKey)
    {
        if (!state.IsTypingKeys)
            return false;
        Update(state =>
        {
            if (ScanCodes.Modifier(scanCode, isExtended) is { } modifier)
            {
                // The first modifier down starts afresh: a key typed before it was not typed while it was held.
                if (state.TypedDown == Modifiers.None)
                {
                    state.TypedKeyWhileHeld = false;
                    state.TypedModifiers = Modifiers.None;
                }
                state.TypedDown |= modifier;
                state.TypedModifiers |= modifier;
                return;
            }
            state.TypedKeyWhileHeld = true;
            if (ScanCodes.Usage(scanCode, isExtended, virtualKey) is not { } usage
                || state.Capabilities?.Takes(usage) != true)
            {
                state.Show(new Notice.KeyNotTaken());
                return;
            }
            state.Held = Modifiers.None;
            if (state.IsReady && state.Target() is { } target)
                state.Report(AppendStrokeRule.Execute(new KeyStroke(state.TypedDown, usage), state.Configuration, target));
        });
        return true;
    }

    /// <summary>A key went up. Returns whether it was taken, as <see cref="TypedKeyDown"/> does.</summary>
    public bool TypedKeyUp(uint scanCode, bool isExtended)
    {
        if (!state.IsTypingKeys)
            return false;
        if (ScanCodes.Modifier(scanCode, isExtended) is not { } modifier)
            return true;
        Update(state =>
        {
            state.TypedDown &= ~modifier;
            if (state.TypedDown != Modifiers.None)
                return;
            var pressed = state.TypedModifiers;
            var keyWent = state.TypedKeyWhileHeld;
            state.TypedModifiers = Modifiers.None;
            state.TypedKeyWhileHeld = false;
            if (pressed == Modifiers.None || keyWent)
                return;
            state.Held = Modifiers.None;
            if (state.IsReady && state.Target() is { } target)
                state.Report(AppendStrokeRule.Execute(new KeyStroke(pressed, 0), state.Configuration, target));
        });
        return true;
    }
}
