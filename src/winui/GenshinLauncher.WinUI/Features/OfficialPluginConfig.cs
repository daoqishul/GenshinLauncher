using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using unlockfps_nc.Model;
using unlockfps_nc.Service;

namespace FpsUnlocker.App.Features;

public enum FufuFeatureKind
{
    Toggle,
    Number,
    Key,
    Text
}

public sealed class FufuFeatureDefinition
{
    public required string Name { get; init; }
    public required string Section { get; init; }
    public required string Description { get; init; }
    public required string Group { get; init; }
    public required string Keywords { get; init; }
    public FufuFeatureKind Kind { get; init; } = FufuFeatureKind.Toggle;
    public double Minimum { get; init; } = -1_000_000;
    public double Maximum { get; init; } = 1_000_000;
    public int Decimals { get; init; } = 3;
}

public sealed class KeyOption
{
    public KeyOption(int vk, string display)
    {
        Vk = vk;
        Display = display;
    }

    public int Vk { get; set; }
    public string Display { get; set; }
    public override string ToString() => Display;
}

public sealed class FufuFeatureViewModel : INotifyPropertyChanged
{
    private readonly FufuExtrasManager _manager;
    private readonly FufuFeatureDefinition _definition;
    private bool _enabled;
    private string _numberText;
    private string _textValue;
    private KeyOption _selectedKey;

    public FufuFeatureViewModel(FufuExtrasManager manager, FufuFeatureDefinition definition,
        bool enabled, double number, int key, string text)
    {
        _manager = manager;
        _definition = definition;
        _enabled = enabled;
        _numberText = number.ToString("0.###", CultureInfo.InvariantCulture);
        _textValue = text;
        KeyOptions = FufuExtrasManager.CreateKeyOptions();
        _selectedKey = KeyOptions.FirstOrDefault(k => k.Vk == key) ?? KeyOptions[0];
    }

    public FufuFeatureDefinition Definition => _definition;
    public string DisplayName => _definition.Name;
    public string Description => _definition.Description;
    public string GroupName => _definition.Group;
    public string Keywords => _definition.Keywords;
    public string Section => _definition.Section;
    public bool Installed => _manager.Installed;
    public bool HasToggle => _definition.Kind == FufuFeatureKind.Toggle;
    public bool HasNumber => _definition.Kind == FufuFeatureKind.Number;
    public bool HasKey => _definition.Kind == FufuFeatureKind.Key;
    public bool HasText => _definition.Kind == FufuFeatureKind.Text;
    public ObservableCollection<KeyOption> KeyOptions { get; }
    public string Unit => "";

    public bool IsEnabled
    {
        get => _enabled;
        set
        {
            if (!HasToggle || _enabled == value)
                return;
            _enabled = value;
            _manager.SetEnabled(this, value);
            OnPropertyChanged();
        }
    }

    public string NumberText
    {
        get => _numberText;
        set
        {
            if (!HasNumber || _numberText == value)
                return;
            _numberText = value;
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            {
                number = Math.Clamp(number, _definition.Minimum, _definition.Maximum);
                _manager.SetNumber(this, number);
            }
            OnPropertyChanged();
        }
    }

    public string TextValue
    {
        get => _textValue;
        set
        {
            if (!HasText || _textValue == value)
                return;
            _textValue = value;
            _manager.SetText(this, value);
            OnPropertyChanged();
        }
    }

    public KeyOption SelectedKey
    {
        get => _selectedKey;
        set
        {
            if (!HasKey || value == null || ReferenceEquals(_selectedKey, value))
                return;
            _selectedKey = value;
            _manager.SetKey(this, value.Vk);
            OnPropertyChanged();
        }
    }

    public string SearchText =>
        $"{DisplayName} {Description} {GroupName} {Keywords} {Section}".ToLowerInvariant();

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}

public sealed class FufuGroupViewModel
{
    public FufuGroupViewModel(string name, IEnumerable<FufuFeatureViewModel> features)
    {
        Name = name;
        Features = features.ToList();
    }

    public string Name { get; }
    public IReadOnlyList<FufuFeatureViewModel> Features { get; }
    public bool IsEnabled
    {
        get => Features.Count > 0 && Features.All(f => !f.HasToggle || f.IsEnabled);
        set
        {
            foreach (var feature in Features.Where(f => f.HasToggle))
                feature.IsEnabled = value;
        }
    }
}

/// <summary>
/// Reads every feature from the official FufuLauncher.UnlockerIsland
/// config.ini next to the plugin DLL. No hard-coded feature list is used.
/// </summary>
public sealed class FufuExtrasManager
{
    private readonly ConfigService _configService;
    private readonly Config _config;
    private bool _liteMode;

    public FufuExtrasManager(ConfigService configService)
    {
        _configService = configService;
        _config = configService.Config;
        PluginDirectory = Path.Combine(AppContext.BaseDirectory, "Plugins");
        FullDllPath = Path.Combine(PluginDirectory, "FufuLauncher.UnlockerIsland.dll");
        FullIniPath = Path.Combine(PluginDirectory, "config.ini");
        LiteDllPath = Path.Combine(PluginDirectory, "YuanShen-UnlockerLite", "YuanShen-UnlockerLite.dll");
        LiteIniPath = Path.Combine(PluginDirectory, "YuanShen-UnlockerLite", "Config.ini");
        _liteMode = _config.UseLitePlugin;
    }

    public string PluginDirectory { get; }
    public string FullDllPath { get; }
    public string FullIniPath { get; }
    public string LiteDllPath { get; }
    public string LiteIniPath { get; }
    public bool LiteMode => _liteMode;
    public string DllPath => _liteMode ? LiteDllPath : FullDllPath;
    public string IniPath => _liteMode ? LiteIniPath : FullIniPath;
    public bool Installed => File.Exists(DllPath) && File.Exists(IniPath);
    public ObservableCollection<FufuFeatureViewModel> Features { get; } = new();
    public ObservableCollection<FufuGroupViewModel> Groups { get; } = new();
    public bool AnyEnabled
    {
        get
        {
            var toggle = Features.Where(f => f.HasToggle).ToList();
            return toggle.Count > 0 && toggle.Any(f => f.IsEnabled);
        }
    }

    public void Initialize()
    {
        Features.Clear();
        Groups.Clear();

        if (File.Exists(IniPath))
        {
            foreach (var section in ReadSections(IniPath))
            {
                if (section.Name.Equals("General", StringComparison.OrdinalIgnoreCase) ||
                    section.Name.Equals("DEV", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (!section.Values.TryGetValue("Type", out var type) ||
                    string.IsNullOrWhiteSpace(type))
                    continue;
                if (!section.Values.TryGetValue("Value", out var rawValue))
                    rawValue = "";
                if (!section.Values.TryGetValue("Name", out var displayName) ||
                    string.IsNullOrWhiteSpace(displayName))
                    displayName = section.Name;

                type = type.Trim().ToLowerInvariant();
                var kind = FufuFeatureKind.Text;
                double number = 0;
                var key = 0;
                var enabled = true;

                if (type == "bool")
                {
                    kind = FufuFeatureKind.Toggle;
                    enabled = rawValue.Trim() != "0" &&
                              !string.Equals(rawValue.Trim(), "false", StringComparison.OrdinalIgnoreCase);
                }
                else if (type == "key")
                {
                    kind = FufuFeatureKind.Key;
                    int.TryParse(rawValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out key);
                }
                else
                {
                    var isNumeric = type is "int" or "float" ||
                        (type == "string" && double.TryParse(rawValue, NumberStyles.Float,
                            CultureInfo.InvariantCulture, out _));
                    if (isNumeric)
                    {
                        kind = FufuFeatureKind.Number;
                        double.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
                    }
                    else
                    {
                        kind = FufuFeatureKind.Text;
                    }
                }

                var definition = new FufuFeatureDefinition
                {
                    Name = displayName.Trim(),
                    Section = section.Name,
                    Description = "",
                    Group = "插件",
                    Keywords = section.Name + " " + displayName,
                    Kind = kind
                };
                Features.Add(new FufuFeatureViewModel(this, definition, enabled, number, key, rawValue));
            }
        }

        if (Features.Count > 0)
            Groups.Add(new FufuGroupViewModel("插件", Features));

        SyncInjection();
    }

    public void SetMode(bool lite)
    {
        if (_liteMode == lite)
            return;
        _liteMode = lite;
        Initialize();
    }

    public void SetEnabled(FufuFeatureViewModel feature, bool enabled) =>
        SetIniValue(feature.Section, enabled ? "1" : "0");

    public void SetNumber(FufuFeatureViewModel feature, double value) =>
        SetIniValue(feature.Section, value.ToString("0.###", CultureInfo.InvariantCulture));

    public void SetKey(FufuFeatureViewModel feature, int vk) =>
        SetIniValue(feature.Section, vk.ToString(CultureInfo.InvariantCulture));

    public void SetText(FufuFeatureViewModel feature, string value) =>
        SetIniValue(feature.Section, value);

    public void SyncInjection()
    {
        _config.DllList ??= new List<string>();
        // Full and lite plugins are mutually exclusive. Remove stale copies of
        // either from old build/portable directories, then inject the selected one.
        var managedNames = new[]
        {
            Path.GetFileName(FullDllPath),
            Path.GetFileName(LiteDllPath)
        };
        _config.DllList.RemoveAll(path => managedNames.Any(name =>
            string.Equals(Path.GetFileName(path), name, StringComparison.OrdinalIgnoreCase)));
        if (Installed)
            _config.DllList.Add(DllPath);

        _configService.Save();
    }

    public double GetRawNumber(string section, double fallback) => fallback;

    public void SetRawNumber(string section, double value) =>
        SetIniValue(section, value.ToString("0.###", CultureInfo.InvariantCulture));

    public static ObservableCollection<KeyOption> CreateKeyOptions()
    {
        var items = new ObservableCollection<KeyOption> { new(0, "无") };
        for (var vk = 0x70; vk <= 0x7B; vk++)
            items.Add(new KeyOption(vk, "F" + (vk - 0x6F)));
        items.Add(new KeyOption(0x24, "Home"));
        items.Add(new KeyOption(0x23, "End"));
        items.Add(new KeyOption(0x21, "PageUp"));
        items.Add(new KeyOption(0x22, "PageDown"));
        items.Add(new KeyOption(0x2D, "Insert"));
        items.Add(new KeyOption(0x2E, "Delete"));
        return items;
    }

    private sealed class IniSection
    {
        public IniSection(string name) => Name = name;
        public string Name { get; }
        public Dictionary<string, string> Values { get; } = new(StringComparer.OrdinalIgnoreCase);
    }

    private static List<IniSection> ReadSections(string path)
    {
        var result = new List<IniSection>();
        IniSection? current = null;
        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith(';') || line.StartsWith('#'))
                continue;
            if (line.StartsWith('[') && line.EndsWith(']'))
            {
                current = new IniSection(line[1..^1].Trim());
                result.Add(current);
                continue;
            }
            if (current == null)
                continue;
            var index = line.IndexOf('=');
            if (index <= 0)
                continue;
            current.Values[line[..index].Trim()] = line[(index + 1)..].Trim();
        }
        return result;
    }

    private void SetIniValue(string section, string value)
    {
        if (!File.Exists(IniPath))
            return;

        var bytes = File.ReadAllBytes(IniPath);
        var hasBom = bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF;
        var lines = File.ReadAllLines(IniPath).ToList();
        var inSection = false;
        var replaced = false;
        for (var i = 0; i < lines.Count; i++)
        {
            var trimmed = lines[i].Trim();
            if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
            {
                inSection = string.Equals(trimmed[1..^1].Trim(), section,
                    StringComparison.OrdinalIgnoreCase);
                continue;
            }
            if (!inSection)
                continue;
            var index = lines[i].IndexOf('=');
            if (index <= 0)
                continue;
            if (!lines[i][..index].Trim().Equals("Value", StringComparison.OrdinalIgnoreCase))
                continue;
            lines[i] = lines[i][..(index + 1)] + " " + value;
            replaced = true;
            break;
        }
        if (!replaced)
            return;

        File.WriteAllLines(IniPath, lines, new UTF8Encoding(hasBom));
    }
}
