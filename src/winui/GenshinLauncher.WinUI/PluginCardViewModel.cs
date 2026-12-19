using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using FpsUnlocker.App.Features;
using Microsoft.UI.Xaml;

namespace GenshinLauncher.WinUI;

public sealed class PluginCardViewModel : INotifyPropertyChanged
{
    private readonly Action<bool> _setEnabled;
    private readonly Action<string>? _setNumber;
    private readonly Action<string>? _setText;
    private readonly Action<KeyOption>? _setKey;
    private bool _enabled;
    private string _numberText;
    private string _textValue;
    private KeyOption? _selectedKey;

    public PluginCardViewModel(string title, string description, bool enabled, bool installed,
        Action<bool> setEnabled, bool hasNumber = false, string? numberText = null,
        Action<string>? setNumber = null, string? searchText = null)
    {
        Title = title;
        Description = description;
        SearchText = searchText ?? (title + " " + description);
        Installed = installed;
        _enabled = enabled;
        _setEnabled = setEnabled;
        HasNumber = hasNumber;
        _numberText = numberText ?? "";
        _setNumber = setNumber;
        _textValue = "";
        HasToggle = true;
        HasText = false;
        IsLong = false;
    }

    public PluginCardViewModel(FufuFeatureViewModel feature)
    {
        Title = feature.DisplayName;
        Description = feature.Description;
        SearchText = feature.DisplayName + " " + feature.Description + " " +
                     feature.GroupName + " " + feature.Keywords + " " + feature.Section;
        Installed = feature.Installed;
        HasToggle = feature.HasToggle;
        HasText = feature.HasText;
        _enabled = feature.HasToggle ? feature.IsEnabled : true;
        _setEnabled = value =>
        {
            if (feature.HasToggle)
                feature.IsEnabled = value;
        };
        HasNumber = feature.HasNumber;
        HasKey = feature.HasKey;
        _numberText = feature.NumberText;
        _textValue = feature.TextValue;
        KeyOptions = feature.KeyOptions;
        _selectedKey = feature.SelectedKey;
        _setNumber = feature.HasNumber ? value => feature.NumberText = value : null;
        _setText = feature.HasText ? value => feature.TextValue = value : null;
        _setKey = feature.HasKey ? value => feature.SelectedKey = value : null;
        IsLong = feature.HasKey;
    }

    public string Title { get; }
    public string Description { get; }
    public string SearchText { get; }
    public bool Installed { get; }
    public bool HasToggle { get; }
    public bool HasNumber { get; }
    public bool HasKey { get; }
    public bool HasText { get; }
    public bool IsLong { get; }
    public double CardWidth => IsLong ? 408 : 200;
    public Visibility NumberVisibility => HasNumber ? Visibility.Visible : Visibility.Collapsed;
    public Visibility KeyVisibility => HasKey ? Visibility.Visible : Visibility.Collapsed;
    public Visibility TextVisibility => HasText ? Visibility.Visible : Visibility.Collapsed;
    public Visibility ToggleVisibility => HasToggle ? Visibility.Visible : Visibility.Collapsed;
    public Visibility CompactVisibility => IsLong ? Visibility.Collapsed : Visibility.Visible;
    public Visibility LongVisibility => IsLong ? Visibility.Visible : Visibility.Collapsed;
    public ObservableCollection<KeyOption>? KeyOptions { get; }

    public bool Enabled
    {
        get => _enabled;
        set
        {
            if (_enabled == value)
                return;
            _enabled = value;
            _setEnabled(value);
            OnPropertyChanged();
        }
    }

    public string NumberText
    {
        get => _numberText;
        set
        {
            if (_numberText == value)
                return;
            _numberText = value;
            _setNumber?.Invoke(value);
            OnPropertyChanged();
        }
    }

    public KeyOption? SelectedKey
    {
        get => _selectedKey;
        set
        {
            if (ReferenceEquals(_selectedKey, value) || value == null)
                return;
            _selectedKey = value;
            _setKey?.Invoke(value);
            OnPropertyChanged();
        }
    }

    public string TextValue
    {
        get => _textValue;
        set
        {
            if (_textValue == value)
                return;
            _textValue = value;
            _setText?.Invoke(value);
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
