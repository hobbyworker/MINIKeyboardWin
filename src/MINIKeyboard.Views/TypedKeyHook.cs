using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;

namespace MINIKeyboard.Views;

/// <summary>
/// Type on Keyboard: takes the keys typed before Windows does, so the ones it keeps for itself — Win, Alt+Tab, Alt+F4,
/// Ctrl+Esc, Alt+Space — go to the selected key as the others do, instead of opening Start or closing the window.
/// </summary>
/// <remarks>
/// <para>
/// A low-level keyboard hook, in only while typing is on and the window is active. It takes a key only when the window
/// is in front and would take it itself (<c>takesKeys</c>); every other key goes on as if it were not there. A key
/// taken down is taken up too, and one Windows saw go down it sees come up, so no key stays held on either side.
/// All the keys come through it while it takes them, in the order they were typed, and are handed to the window after
/// the hook has returned — a hook that is slow to answer is dropped by Windows. Ctrl+Alt+Del and Win+L stay
/// Windows' own.
/// </para>
/// <para>
/// Not with a screen reader running: its keys come through the same way, and it would lose them.
/// </para>
/// </remarks>
internal sealed unsafe partial class TypedKeyHook : IDisposable
{
    private const int HookKeyboardLowLevel = 13;
    private const uint FlagExtended = 0x01;
    private const uint FlagUp = 0x80;
    private const uint GetScreenReader = 0x0046;
    private const int VirtualKeyPause = 0x13;

    /// <summary>The one hook in place — the callback Windows calls has no other way to it.</summary>
    private static TypedKeyHook? current;

    private readonly nint window;
    private readonly Func<bool> takesKeys;
    private readonly Action<uint, bool, int> keyDown;
    private readonly Action<uint, bool> keyUp;
    private readonly DispatcherQueue queue;
    private readonly HashSet<(uint ScanCode, bool IsExtended)> held = [];
    private nint hook;
    private bool wanted;

    /// <param name="window">The window the keys are typed in.</param>
    /// <param name="takesKeys">Whether the window takes the keys typed now.</param>
    /// <param name="keyDown">A key taken going down: its scan code, the extended flag and its virtual key.</param>
    /// <param name="keyUp">A key taken coming up.</param>
    /// <param name="queue">The window's thread, which the hook is put in from and hands the keys to.</param>
    internal TypedKeyHook(nint window, Func<bool> takesKeys, Action<uint, bool, int> keyDown, Action<uint, bool> keyUp,
        DispatcherQueue queue)
    {
        this.window = window;
        this.takesKeys = takesKeys;
        this.keyDown = keyDown;
        this.keyUp = keyUp;
        this.queue = queue;
    }

    /// <summary>Puts the hook in or takes it out: in while typing is on and the window is active.</summary>
    /// <remarks>A hook taken out waits for the keys it took down to come up.</remarks>
    internal void Update(bool typing)
    {
        var was = wanted;
        wanted = typing && !ScreenReaderRunning();
        // Keys held while the window was left came up where the hook couldn't see them — Ctrl+Alt+Del's.
        if (wanted && !was)
            held.Clear();
        if (wanted && hook == 0 && current is null)
        {
            hook = SetWindowsHookExW(HookKeyboardLowLevel, &Callback, GetModuleHandleW(null), 0);
            if (hook != 0)
                current = this;
        }
        else if (!wanted && held.Count == 0)
            Remove();
    }

    public void Dispose()
    {
        wanted = false;
        held.Clear();
        Remove();
    }

    private void Remove()
    {
        if (hook == 0)
            return;
        UnhookWindowsHookEx(hook);
        hook = 0;
        if (current == this)
            current = null;
    }

    /// <summary>Whether a key Windows reports is the window's: if so it goes there and no further.</summary>
    private bool Take(in KeyboardInput input)
    {
        // Not a key: the Ctrl Windows makes up before AltGr, on layouts that have one, and the like. Windows doesn't need it
        // while the AltGr itself is taken.
        if (input.ScanCode > 0xFF)
            return wanted && GetForegroundWindow() == window && takesKeys();
        var virtualKey = (int)input.VirtualKey;
        var key = (input.ScanCode, IsExtended: (input.Flags & FlagExtended) != 0);
        // Print Screen with Alt held and Pause with Ctrl held come under codes of their own, and may come up under the
        // others: one key, one name.
        if (key is (0x54, false))
            key = (0x37, true);
        else if (key is (0x46, true))
            (key, virtualKey) = ((0x45, false), VirtualKeyPause);
        if ((input.Flags & FlagUp) != 0)
        {
            if (!held.Remove(key))
                return false;
            queue.TryEnqueue(() => keyUp(key.ScanCode, key.IsExtended));
            if (!wanted && held.Count == 0)
                queue.TryEnqueue(() =>
                {
                    if (!wanted && held.Count == 0)
                        Remove();
                });
            return true;
        }
        var taking = wanted && GetForegroundWindow() == window && takesKeys();
        if (held.Contains(key))
        {
            // Held down, it repeats nothing; and past the window, a key whose coming up was missed — Windows has it.
            if (taking)
                return true;
            held.Remove(key);
            return false;
        }
        // No scan code, nothing to place the key by.
        if (!taking || input.ScanCode == 0)
            return false;
        held.Add(key);
        queue.TryEnqueue(() => keyDown(key.ScanCode, key.IsExtended, virtualKey));
        return true;
    }

    [UnmanagedCallersOnly]
    private static nint Callback(int code, nint message, nint data)
    {
        // Nothing may come out of here but the answer: a key that fails to be taken goes on.
        try
        {
            if (code >= 0 && current is { } hook && hook.Take(*(KeyboardInput*)data))
                return 1;
        }
        catch (Exception)
        {
        }
        return CallNextHookEx(0, code, message, data);
    }

    private static bool ScreenReaderRunning()
    {
        int running = 0;
        return SystemParametersInfoW(GetScreenReader, 0, &running, 0) && running != 0;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KeyboardInput
    {
        public uint VirtualKey;
        public uint ScanCode;
        public uint Flags;
        public uint Time;
        public nuint ExtraInfo;
    }

    [LibraryImport("user32.dll")]
    private static partial nint SetWindowsHookExW(int kind, delegate* unmanaged<int, nint, nint, nint> callback,
        nint module, uint threadId);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool UnhookWindowsHookEx(nint hook);

    [LibraryImport("user32.dll")]
    private static partial nint CallNextHookEx(nint hook, int code, nint message, nint data);

    [LibraryImport("user32.dll")]
    private static partial nint GetForegroundWindow();

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SystemParametersInfoW(uint action, uint parameter, void* value, uint winIni);

    [LibraryImport("kernel32.dll", StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint GetModuleHandleW(string? name);
}
