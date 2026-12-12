using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace TwoKSpeak.App.Ui;

/// <summary>Windows 11 window chrome: dark title bar, rounded corners, a border in the app palette, and glass.</summary>
internal static partial class Dwm
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWA_BORDER_COLOR = 34;
    private const int DWMWA_CAPTION_COLOR = 35;
    private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;
    private const int DWMWCP_ROUND = 2;
    private const int DWMSBT_TRANSIENTWINDOW = 3; // acrylic, the backdrop Windows gives flyouts and menus
    private const int DWMWA_COLOR_DEFAULT = unchecked((int)0xFFFFFFFF);
    private const int Black = 0x000000;
    private const int Border = 0x1B1B1B; // COLORREF is 0x00BBGGRR; grey reads the same either way
    private const int GlassRim = 0x2E2E2E;

    /// <summary>Call from SourceInitialized. Older Windows ignores the attributes it doesn't know.</summary>
    public static void Apply(Window window, bool roundCorners)
    {
        var handle = new WindowInteropHelper(window).Handle;
        Set(handle, DWMWA_USE_IMMERSIVE_DARK_MODE, 1);
        Set(handle, DWMWA_CAPTION_COLOR, Black);
        Set(handle, DWMWA_BORDER_COLOR, Border);
        if (roundCorners)
        {
            Set(handle, DWMWA_WINDOW_CORNER_PREFERENCE, DWMWCP_ROUND);
        }
    }

    /// <summary>
    /// Puts Windows' acrylic blur behind the whole window and makes WPF draw on a clear surface, so the window's own
    /// brushes tint the blur into C17's chrome glass. Needs Windows 11 22H2 (build 22621); false where it isn't
    /// available, and the window keeps its solid background. Call from SourceInitialized, after <see cref="Apply"/>.
    /// </summary>
    public static bool TryGlass(Window window)
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22621))
        {
            return false;
        }
        var handle = new WindowInteropHelper(window).Handle;
        var margins = new Margins { Left = -1, Right = -1, Top = -1, Bottom = -1 };
        if (DwmExtendFrameIntoClientArea(handle, ref margins) != 0 || Set(handle, DWMWA_SYSTEMBACKDROP_TYPE, DWMSBT_TRANSIENTWINDOW) != 0)
        {
            return false;
        }
        Set(handle, DWMWA_BORDER_COLOR, GlassRim);
        // A caption colour paints over the backdrop in the title-bar band, a solid stripe across the top of the glass.
        Set(handle, DWMWA_CAPTION_COLOR, DWMWA_COLOR_DEFAULT);
        HwndSource.FromHwnd(handle)!.CompositionTarget!.BackgroundColor = Colors.Transparent;
        window.Background = Brushes.Transparent;
        return true;
    }

    private static int Set(nint handle, int attribute, int value) =>
        DwmSetWindowAttribute(handle, attribute, ref value, sizeof(int));

    [StructLayout(LayoutKind.Sequential)]
    private struct Margins
    {
        public int Left;
        public int Right;
        public int Top;
        public int Bottom;
    }

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmSetWindowAttribute(nint hwnd, int attribute, ref int value, int size);

    [LibraryImport("dwmapi.dll")]
    private static partial int DwmExtendFrameIntoClientArea(nint hwnd, ref Margins margins);
}
