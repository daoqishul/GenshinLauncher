using System.Text;
using unlockfps_nc.Model;
using unlockfps_nc.Service;

namespace FpsUnlocker.Core;

public sealed class PluginInfo
{
    public required string DisplayName { get; init; }
    public required string Key { get; init; }
    public required string DllPath { get; init; }
    public string IniPath { get; init; } = string.Empty;
    public bool IsCustom { get; init; }
    public bool Installed => File.Exists(DllPath);
    public bool Enabled { get; internal set; }
    public string FileName => Path.GetFileName(DllPath);
    public string Id => IsCustom ? "custom:" + DllPath : Key;
    public string DetailText => IsCustom ? "自定义 DLL" : $"Fufu: {Key}";
}

public sealed class PluginManager
{
    // The official all-in-one plugin now provides these features through its
    // config.ini. No separately injected base-plugin DLLs remain.
    private static readonly (string Key, string Name)[] KnownPlugins = Array.Empty<(string, string)>();

    private static readonly string[] SuppressedDllNames =
    {
        // RedirectCraft is now part of the FufuExtras collection so it can also
        // carry a configurable keyboard shortcut without double-hooking.
        "RedirectCraft.dll"
    };

    // FufuExtras is driven by the home feature cards and must stay in DllList,
    // but it is not an "extra DLL" plugin card.
    private static readonly string[] NonCardDllNames =
    {
        "FufuExtras.dll",
        "FufuLauncher.UnlockerIsland.dll",
        "YuanShen-UnlockerLite.dll"
    };

    private readonly ConfigService _configService;
    private readonly Config _config;
    private readonly List<PluginInfo> _plugins = new();

    public PluginManager(ConfigService configService)
    {
        _configService = configService;
        _config = configService.Config;
        PluginDirectory = Path.Combine(AppContext.BaseDirectory, "Plugins");
        Directory.CreateDirectory(PluginDirectory);
    }

    public string PluginDirectory { get; }
    public IReadOnlyList<PluginInfo> Plugins => _plugins;

    public IEnumerable<string> EnabledDllPaths =>
        _plugins.Where(p => p.Enabled && p.Installed).Select(p => p.DllPath);

    public void Initialize()
    {
        _plugins.Clear();

        foreach (var (key, name) in KnownPlugins)
        {
            var dllPath = Path.Combine(PluginDirectory, key + ".dll");
            var iniPath = Path.Combine(PluginDirectory, key + ".ini");

            if (!File.Exists(iniPath))
                CreateDefaultIni(iniPath, key);

            var info = new PluginInfo
            {
                Key = key,
                DisplayName = name,
                DllPath = dllPath,
                IniPath = iniPath
            };

            info.Enabled = info.Installed && ReadIniValue(iniPath, key);
            _plugins.Add(info);
        }

        // Any DLL in config that is not one of the six known plugins becomes a
        // custom plugin card, so Settings -> DLL and the home page stay in sync.
        foreach (var path in (_config.DllList ?? new List<string>()).Where(File.Exists))
        {
            if (SuppressedDllNames.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
                continue;
            if (NonCardDllNames.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
                continue;

            if (_plugins.Any(p => string.Equals(p.DllPath, path, StringComparison.OrdinalIgnoreCase)))
                continue;

            var fileName = Path.GetFileName(path);
            if (_plugins.Any(p => !p.IsCustom &&
                                  string.Equals(p.FileName, fileName, StringComparison.OrdinalIgnoreCase)))
                continue;

            _plugins.Add(new PluginInfo
            {
                Key = Path.GetFileNameWithoutExtension(path),
                DisplayName = Path.GetFileNameWithoutExtension(path),
                DllPath = path,
                IsCustom = true,
                Enabled = true
            });
        }

        _config.DllList?.RemoveAll(path =>
            SuppressedDllNames.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase));

        ApplySavedOrder();
        SyncConfigDllList();
    }

    public void SetEnabled(PluginInfo plugin, bool enabled)
    {
        if (!plugin.Installed)
            return;

        if (!plugin.IsCustom)
            WriteIniValue(plugin.IniPath, plugin.Key, enabled);

        plugin.Enabled = enabled;
        SyncConfigDllList();
        _configService.Save();
    }

    public double GetCardWidth(string id, double fallback)
    {
        return _config.CardWidths.TryGetValue(id, out var width)
            ? Math.Clamp(width, 180, 500)
            : fallback;
    }

    public void SetCardWidth(string id, double width)
    {
        _config.CardWidths[id] = Math.Clamp(width, 180, 500);
        _configService.Save();
    }

    public bool AddCustomDll(string path)    {
        if (!File.Exists(path))
            return false;

        if (_plugins.Any(p => string.Equals(p.DllPath, path, StringComparison.OrdinalIgnoreCase)))
            return false;

        if (NonCardDllNames.Contains(Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
            return false;

        var fileName = Path.GetFileName(path);
        if (_plugins.Any(p => string.Equals(p.FileName, fileName, StringComparison.OrdinalIgnoreCase)))
            return false;

        var info = new PluginInfo
        {
            Key = Path.GetFileNameWithoutExtension(path),
            DisplayName = Path.GetFileNameWithoutExtension(path),
            DllPath = path,
            IsCustom = true,
            Enabled = true
        };

        _plugins.Add(info);
        SyncConfigDllList();
        _configService.Save();
        return true;
    }

    public bool RemoveCustomDll(PluginInfo plugin)
    {
        if (!plugin.IsCustom)
            return false;

        _plugins.Remove(plugin);
        SyncConfigDllList();
        _configService.Save();
        return true;
    }

    public void Reorder(IReadOnlyList<PluginInfo> ordered)
    {
        var byId = ordered.ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);
        var result = new List<PluginInfo>(_plugins.Count);

        foreach (var plugin in ordered)
        {
            var match = _plugins.FirstOrDefault(p => string.Equals(p.Id, plugin.Id, StringComparison.OrdinalIgnoreCase));
            if (match != null)
                result.Add(match);
        }

        foreach (var plugin in _plugins)
        {
            if (!byId.ContainsKey(plugin.Id))
                result.Add(plugin);
        }

        _plugins.Clear();
        _plugins.AddRange(result);
        SaveOrder();
        SyncConfigDllList();
        _configService.Save();
    }

    public void RefreshEnabledFromIni()
    {
        foreach (var plugin in _plugins.Where(p => !p.IsCustom))
            plugin.Enabled = plugin.Installed && ReadIniValue(plugin.IniPath, plugin.Key);

        SyncConfigDllList();
        _configService.Save();
    }

    private void ApplySavedOrder()
    {
        if (_config.PluginOrder is not { Count: > 0 } order)
            return;

        var rank = order
            .Select((id, index) => (id, index))
            .ToDictionary(x => x.id, x => x.index, StringComparer.OrdinalIgnoreCase);

        _plugins.Sort((a, b) =>
        {
            var hasA = rank.TryGetValue(a.Id, out var ia);
            var hasB = rank.TryGetValue(b.Id, out var ib);
            if (hasA && hasB) return ia.CompareTo(ib);
            if (hasA) return -1;
            if (hasB) return 1;
            return 0;
        });
    }

    private void SaveOrder()
    {
        _config.PluginOrder = _plugins.Select(p => p.Id).ToList();
    }

    private void SyncConfigDllList()
    {
        _config.DllList ??= new List<string>();

        var result = new List<string>();
        var knownFileNames = new HashSet<string>(
            _plugins.Where(p => !p.IsCustom).Select(p => p.FileName),
            StringComparer.OrdinalIgnoreCase);

        var ordered = _config.HomePluginPriority
            ? _plugins.OrderBy(p => p.IsCustom ? 1 : 0).ToList()
            : _plugins.ToList();

        foreach (var plugin in ordered)
        {
            if (plugin.IsCustom && knownFileNames.Contains(plugin.FileName))
                continue;

            // Known home plugins are always injected so their switches can be
            // toggled while the game is already running. Each plugin no-ops when
            // its INI Value is 0.
            if ((!plugin.IsCustom || plugin.Enabled) && plugin.Installed &&
                !result.Contains(plugin.DllPath, StringComparer.OrdinalIgnoreCase))
            {
                result.Add(plugin.DllPath);
            }
        }

        // Preserve DLLs added by older configs that are not represented as cards.
        foreach (var path in _config.DllList)
        {
            var fileName = Path.GetFileName(path);
            if (SuppressedDllNames.Contains(fileName, StringComparer.OrdinalIgnoreCase) ||
                knownFileNames.Contains(fileName))
                continue;

            if (File.Exists(path) && !result.Contains(path, StringComparer.OrdinalIgnoreCase))
                result.Add(path);
        }

        _config.DllList = result;
    }

    private static bool ReadIniValue(string iniPath, string section)
    {
        if (!File.Exists(iniPath))
            return true;

        return GetPrivateProfileIntA(section, "Value", 1, iniPath) != 0;
    }

    private static void CreateDefaultIni(string iniPath, string section)
    {
        var text = new StringBuilder()
            .Append("; FufuLauncher.UnlockerIsland original option: ").Append(section).Append("\r\n")
            .Append("; 1 = enabled, 0 = disabled (restart the game after editing)\r\n")
            .Append('[').Append(section).Append("]\r\n")
            .Append("Value=1\r\n")
            .ToString();

        try
        {
            File.WriteAllText(iniPath, text, Encoding.ASCII);
        }
        catch
        {
            // The plugin simply stays disabled if the plugin folder is not writable.
        }
    }

    private static void WriteIniValue(string iniPath, string section, bool enabled)
    {
        try
        {
            WritePrivateProfileStringA(section, "Value", enabled ? "1" : "0", iniPath);
        }
        catch
        {
            // Ignore; the caller refreshes from disk on the next start.
        }
    }

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private static extern int GetPrivateProfileIntA(string section, string key, int defaultValue, string path);

    [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Ansi)]
    private static extern bool WritePrivateProfileStringA(string section, string key, string value, string path);
}
