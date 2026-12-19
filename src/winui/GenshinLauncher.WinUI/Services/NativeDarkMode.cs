using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace GenshinLauncher.WinUI.Services;

/// <summary>
/// Opts Win32 popup menus (the tray context menu) into the system's
/// dark/light theme. These are the undocumented uxtheme ordinals used by
/// Windows 10 1809+ / Windows 11 shell menus.
/// </summary>
public static class NativeDarkMode
{
    private const int ForceDark = 2;
    private const int ForceLight = 3;

    [DllImport("uxtheme.dll", EntryPoint = "#135", SetLastError = true)]
    private static extern int SetPreferredAppMode(int preferredAppMode);

    [DllImport("uxtheme.dll", EntryPoint = "#136")]
    private static extern void FlushMenuThemes();

    [DllImport("uxtheme.dll", EntryPoint = "#133")]
    private static extern bool AllowDarkModeForWindow(IntPtr hwnd, bool allow);

    public static bool IsSystemDark()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
        }
        catch
        {
            return true;
        }
    }

    public static void Initialize(bool dark)
    {
        try
        {
            SetPreferredAppMode(dark ? ForceDark : ForceLight);
            FlushMenuThemes();
        }
        catch
        {
        }
    }

    public static void PrepareWindow(IntPtr hwnd)
    {
        try
        {
            AllowDarkModeForWindow(hwnd, true);
        }
        catch
        {
        }
    }

    public static void ApplyTheme(bool dark)
    {
        try
        {
            SetPreferredAppMode(dark ? ForceDark : ForceLight);
            FlushMenuThemes();
        }
        catch
        {
        }
    }
}
