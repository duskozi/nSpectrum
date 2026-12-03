using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace nSpectrum.App.Rack;

/// <summary>
/// Keeps an "always on top" window really on top. WPF's <see cref="Window.Topmost"/> stays true
/// when Windows pushes the window down (Show desktop, Win+D, another topmost window or the taskbar
/// taking the top of the topmost band), so the window can end up behind other windows while its
/// menu still shows it as on top. This puts it back at the top of the topmost band, without
/// activating it, whenever it loses focus, is restored or shown again.
/// </summary>
internal static class TopmostKeeper
{
    public static void Attach(Window window)
    {
        window.Deactivated += (_, _) => Reassert(window);
        window.StateChanged += (_, _) => { if (window.WindowState == WindowState.Normal) Reassert(window); };
        window.IsVisibleChanged += (_, _) => { if (window.IsVisible) Reassert(window); };
    }

    /// <summary>Moves the window to the top of the topmost band if it is set to stay on top.</summary>
    public static void Reassert(Window window)
    {
        if (!window.Topmost || !window.IsVisible || window.WindowState == WindowState.Minimized) return;
        var hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == 0) return;
        SetWindowPos(hwnd, HwndTopmost, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate | SwpNoOwnerZOrder);
    }

    private static readonly nint HwndTopmost = -1;
    private const uint SwpNoSize = 0x0001, SwpNoMove = 0x0002, SwpNoActivate = 0x0010, SwpNoOwnerZOrder = 0x0200;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(nint hwnd, nint insertAfter, int x, int y, int cx, int cy, uint flags);
}
