using Microsoft.Win32;

namespace TwoKSpeak.App.Settings;

/// <summary>Start-with-Windows via the per-user Run key (no admin rights, starts at logon).</summary>
public static class Autostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "2KSpeak";

    public static void Apply(bool enabled, string executable)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true)
            ?? Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled)
        {
            key.SetValue(ValueName, $"\"{executable}\"");
        }
        else if (key.GetValue(ValueName) is not null)
        {
            key.DeleteValue(ValueName);
        }
    }

    /// <summary>Re-points a registration whose exe no longer exists (the app moved) at <paramref name="executable"/>.</summary>
    public static void RepairPath(string executable)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key?.GetValue(ValueName) is string registered && !File.Exists(registered.Trim('"')))
            {
                key.SetValue(ValueName, $"\"{executable}\"");
            }
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
            // Start-with-Windows stays as it was; Settings shows its real state.
        }
    }

    public static bool IsRegistered()
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey);
        return key?.GetValue(ValueName) is not null;
    }
}
