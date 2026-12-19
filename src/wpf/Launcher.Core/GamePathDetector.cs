using Microsoft.Win32;

namespace FpsUnlocker.Core;

public static class GamePathDetector
{
    public static IReadOnlyList<string> Detect()
    {
        var results = new List<string>();

        AddRegistryPath(results, @"SOFTWARE\Cognosphere\HYP\1_1\hk4e_global", "GenshinImpact.exe");
        AddRegistryPath(results, @"SOFTWARE\miHoYo\HYP\1_1\hk4e_cn", "YuanShen.exe");

        return results.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
    }

    public static bool IsValidGamePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            return false;

        var fileName = Path.GetFileNameWithoutExtension(path);
        if (fileName is not ("GenshinImpact" or "YuanShen"))
            return false;

        var directory = Path.GetDirectoryName(path);
        return directory != null && Directory.Exists(Path.Combine(directory, fileName + "_Data"));
    }

    private static void AddRegistryPath(List<string> results, string subKey, string exeName)
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(subKey);
            if (key?.GetValue("GameInstallPath") is string installPath && !string.IsNullOrWhiteSpace(installPath))
            {
                var fullPath = Path.Combine(installPath, exeName).Replace('/', '\\');
                if (File.Exists(fullPath))
                    results.Add(fullPath);
            }
        }
        catch
        {
            // Registry access is best effort.
        }
    }
}
