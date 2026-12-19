using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using FpsUnlocker.App.Features;
using FpsUnlocker.Core;
using GenshinLauncher.WinUI.Services;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using unlockfps_nc.Model;
using unlockfps_nc.Service;
using Windows.Graphics;
using WinRT.Interop;
using Color = Windows.UI.Color;
using Colors = Microsoft.UI.Colors;

namespace GenshinLauncher.WinUI;

public sealed partial class MainWindow : Window
{
    private readonly ConfigService _configService;
    private readonly Config _config;
    private readonly ProcessService _processService;
    private readonly PluginManager _pluginManager;
    private readonly FufuExtrasManager _fufuManager;
    private readonly TrayIconService? _tray;
    public ObservableCollection<PluginCardViewModel> Cards { get; } = new();

    private bool _syncing = true;
    private bool _gameRunning;
    private bool _allowClose;
    private bool _servicesShutdown;
    private IntPtr _hwnd;
    private bool _windowHidden;

    public MainWindow(ConfigService configService, ProcessService processService,
        PluginManager pluginManager, FufuExtrasManager fufuManager)
    {
        InitializeComponent();
        _configService = configService;
        _config = configService.Config;
        _processService = processService;
        _pluginManager = pluginManager;
        _fufuManager = fufuManager;

        PluginItems.ItemsSource = Cards;
        ConfigureWindow();

        _tray = new TrayIconService(WindowNative.GetWindowHandle(this));
        _tray.ShowRequested += (_, _) => DispatcherQueue.TryEnqueue(ShowFromTray);
        _tray.MenuRequested += (_, _) => DispatcherQueue.TryEnqueue(ShowTrayMenu);
        AppWindow.Closing += AppWindow_Closing;
        Nav.Loaded += (_, _) =>
        {
            Nav.IsPaneOpen = false;
            DispatcherQueue.TryEnqueue(() => Nav.IsPaneOpen = false);
            PluginScroll.ChangeView(null, 0, null, true);
            DispatcherQueue.TryEnqueue(() => PluginScroll.ChangeView(null, 0, null, true));
        };

        _processService.GameStarted += (_, _) => DispatcherQueue.TryEnqueue(() => SetGameRunning(true));
        _processService.GameExited += (_, _) => DispatcherQueue.TryEnqueue(() => SetGameRunning(false));

        LoadValues();
        RebuildPluginCards();
        _syncing = false;
    }

    private void ConfigureWindow()
    {
        try
        {
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(TitleBarGrid);
            RootGrid.ActualThemeChanged += (_, _) => ApplyTitleBarColors();
            ApplyTitleBarColors();

            var hwnd = WindowNative.GetWindowHandle(this);
            _hwnd = hwnd;
            NativeDarkMode.PrepareWindow(hwnd);
            var style = GetWindowLong(hwnd, -16);
            style &= ~0x00010000;
            style &= ~0x00040000;
            SetWindowLong(hwnd, -16, style);
            var scale = Math.Max(1.0, GetDpiForWindow(hwnd) / 96.0);
            AppWindow.Resize(new SizeInt32((int)(1044 * scale), (int)(550 * scale)));
            if (AppWindow.Presenter is OverlappedPresenter presenter)
            {
                presenter.IsResizable = false;
                presenter.IsMaximizable = false;
            }
            var icon = Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico");
            if (File.Exists(icon))
                AppWindow.SetIcon(icon);
            SystemBackdrop = new MicaBackdrop { Kind = MicaKind.Base };
        }
        catch
        {
        }
    }

    private void ApplyTitleBarColors()
    {
        try
        {
            var dark = RootGrid.ActualTheme == ElementTheme.Dark;
            var bar = AppWindow.TitleBar;
            bar.ButtonBackgroundColor = Colors.Transparent;
            bar.ButtonInactiveBackgroundColor = Colors.Transparent;
            bar.ButtonForegroundColor = dark ? Colors.White : Colors.Black;
            bar.ButtonInactiveForegroundColor = dark
                ? Color.FromArgb(255, 160, 160, 160)
                : Color.FromArgb(255, 100, 100, 100);
            bar.ButtonHoverBackgroundColor = dark
                ? Color.FromArgb(255, 50, 50, 50)
                : Color.FromArgb(255, 230, 230, 230);
            bar.ButtonHoverForegroundColor = dark ? Colors.White : Colors.Black;
            bar.ButtonPressedBackgroundColor = dark
                ? Color.FromArgb(255, 70, 70, 70)
                : Color.FromArgb(255, 210, 210, 210);
            bar.ButtonPressedForegroundColor = dark ? Colors.White : Colors.Black;
        }
        catch
        {
        }
    }

    private void LoadValues()
    {
        _syncing = true;
        TxtGamePath.Text = _config.GamePath;
        ChkBorderless.IsChecked = _config.PopupWindow;
        ChkFullscreen.IsChecked = _config.Fullscreen;
        ChkCustomRes.IsChecked = _config.UseCustomRes;
        ChkMobileUi.IsChecked = _config.UseMobileUI;
        TxtResX.Text = _config.CustomResX.ToString(CultureInfo.InvariantCulture);
        TxtResY.Text = _config.CustomResY.ToString(CultureInfo.InvariantCulture);
        CmbFullscreenMode.SelectedIndex = _config.IsExclusiveFullscreen ? 1 : 0;
        TxtMonitor.Text = _config.MonitorNum.ToString(CultureInfo.InvariantCulture);
        CmbPriority.SelectedIndex = Math.Clamp(_config.Priority, 0, 5);
        ChkHdr.IsChecked = _config.UseHDR;
        ChkMinimizeToTray.IsChecked = _config.MinimizeToTray;
        ChkLowUsage.IsChecked = _config.ExtremeLowUsage;
        ChkSuspendLoad.IsChecked = _config.SuspendLoad;
        ChkLitePlugin.IsChecked = _config.UseLitePlugin;
        ListDlls.ItemsSource = _pluginManager.Plugins;

        _syncing = false;
    }

    private void RebuildPluginCards()
    {
        Cards.Clear();
        foreach (var feature in _fufuManager.Features)
            Cards.Add(new PluginCardViewModel(feature));

        BtnAddCustomDll.Visibility = _config.UseLitePlugin ? Visibility.Collapsed : Visibility.Visible;
        if (_config.UseLitePlugin)
            return;

        var custom = 0;
        foreach (var plugin in _pluginManager.Plugins)
        {
            if (!plugin.Installed || !plugin.IsCustom)
                continue;
            var p = plugin;
            var title = "DLL" + (++custom);
            Cards.Add(new PluginCardViewModel(title, p.DetailText, p.Enabled, p.Installed,
                enabled => _pluginManager.SetEnabled(p, enabled)));
        }
    }

    private void SetGameRunning(bool running)
    {
        _gameRunning = running;
        BtnStartGame.Content = running ? "关闭游戏" : "启动游戏";
        TxtStatus.Text = running ? "游戏正在运行" : "就绪";
    }

    private void Nav_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItemContainer is NavigationViewItem item && item.Tag is string tag)
            ShowPage(tag);
    }

    private void ShowPage(string tag)
    {
        PluginsPage.Visibility = tag == "plugins" ? Visibility.Visible : Visibility.Collapsed;
        SettingsPage.Visibility = tag == "settings" ? Visibility.Visible : Visibility.Collapsed;
    }

    private void StartGame_Click(object sender, RoutedEventArgs e)
    {
        if (_gameRunning)
        {
            _processService.ForceCloseGame();
            return;
        }
        if (!GamePathDetector.IsValidGamePath(_config.GamePath))
        {
            Nav.SelectedItem = NavSettings;
            ShowPage("settings");
            TxtStatus.Text = "请先设置游戏路径";
            return;
        }
        _configService.Save();
        TxtStatus.Text = "正在启动…";
        if (_processService.StartGame())
            SetGameRunning(true);
        else
            TxtStatus.Text = "启动失败";
    }

    private void StartFromTray()
    {
        if (_gameRunning)
        {
            _processService.ForceCloseGame();
            return;
        }
        if (!GamePathDetector.IsValidGamePath(_config.GamePath))
        {
            ShowFromTray();
            Nav.SelectedItem = NavSettings;
            ShowPage("settings");
            TxtStatus.Text = "请先设置游戏路径";
            return;
        }
        _configService.Save();
        TxtStatus.Text = "正在启动…";
        if (_processService.StartGame())
            SetGameRunning(true);
    }

    private void ShowFromTray()
    {
        ApplyLowUsageState(hidden: false);
        AppWindow.Show();
        Activate();
    }

    private void ToggleLowUsageFromTray()
    {
        _config.ExtremeLowUsage = !_config.ExtremeLowUsage;
        _configService.Save();
        _syncing = true;
        ChkLowUsage.IsChecked = _config.ExtremeLowUsage;
        _syncing = false;

        if (_config.ExtremeLowUsage)
        {
            if (!_windowHidden)
            {
                AppWindow.Hide();
                _windowHidden = true;
            }
            ApplyLowUsageState(hidden: true);
        }
        else
        {
            ApplyLowUsageState(hidden: _windowHidden);
        }
    }

    private void ApplyLowUsageState(bool hidden)
    {
        _windowHidden = hidden;
        try
        {
            using var process = Process.GetCurrentProcess();
            process.PriorityClass = hidden && _config.ExtremeLowUsage
                ? ProcessPriorityClass.Idle
                : ProcessPriorityClass.Normal;
        }
        catch
        {
        }

        if (hidden)
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true, true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true, true);
            try
            {
                using var process = Process.GetCurrentProcess();
                SetProcessWorkingSetSize(process.Handle, (IntPtr)(-1), (IntPtr)(-1));
            }
            catch
            {
            }
        }
    }

    private void ExitFromTray() => CloseForApplicationExit();

    private void ShowTrayMenu()
    {
        NativeDarkMode.ApplyTheme(RootGrid.ActualTheme == ElementTheme.Dark);
        var menu = CreatePopupMenu();
        var pluginMenu = CreatePopupMenu();
        var map = new Dictionary<int, PluginCardViewModel>();
        try
        {
            AppendMenuW(menu, 0x0000, (UIntPtr)1, "启动游戏");
            var id = 100;
            foreach (var card in Cards)
            {
                AppendMenuW(pluginMenu, card.Enabled ? 0x0008u : 0u, (UIntPtr)id, card.Title);
                map[id] = card;
                id++;
            }
            AppendMenuW(menu, 0x0010, (UIntPtr)pluginMenu.ToInt64(), "插件");
            AppendMenuW(menu, 0x0800, UIntPtr.Zero, null);
            AppendMenuW(menu, _config.ExtremeLowUsage ? 0x0008u : 0u, (UIntPtr)3, "极低占用模式");
            AppendMenuW(menu, 0x0800, UIntPtr.Zero, null);
            AppendMenuW(menu, 0x0000, (UIntPtr)2, "退出");

            GetCursorPos(out var point);
            SetForegroundWindow(_hwnd);
            var command = (int)TrackPopupMenuEx(menu, 0x0100 | 0x0002, point.X, point.Y, _hwnd, IntPtr.Zero);
            PostMessage(_hwnd, 0, IntPtr.Zero, IntPtr.Zero);
            if (command == 1)
                StartFromTray();
            else if (command == 2)
                ExitFromTray();
            else if (command == 3)
                ToggleLowUsageFromTray();
            else if (map.TryGetValue(command, out var card))
                card.Enabled = !card.Enabled;
        }
        finally
        {
            DestroyMenu(pluginMenu);
            DestroyMenu(menu);
        }
    }

    private void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        if (!_allowClose && _config.MinimizeToTray)
        {
            args.Cancel = true;
            AppWindow.Hide();
            _windowHidden = true;
            ApplyLowUsageState(hidden: true);
            return;
        }
        ShutdownOnce();
    }

    public void CloseForApplicationExit()
    {
        _allowClose = true;
        ShutdownOnce();
        _tray?.Dispose();
        Close();
    }

    private void ShutdownOnce()
    {
        if (_servicesShutdown)
            return;
        _servicesShutdown = true;
        _tray?.Dispose();
        if (Application.Current is App app)
            app.ShutdownServices();
    }

    private void BrowseGame_Click(object sender, RoutedEventArgs e)
    {
        var path = NativeFileDialog.PickGame(_config.GamePath);
        if (string.IsNullOrWhiteSpace(path))
            return;
        _config.GamePath = path;
        _configService.Save();
        TxtGamePath.Text = path;
    }

    private void Settings_Changed(object sender, RoutedEventArgs e)
    {
        if (_syncing)
            return;
        _config.PopupWindow = ChkBorderless.IsChecked == true;
        _config.Fullscreen = ChkFullscreen.IsChecked == true;
        _config.UseCustomRes = ChkCustomRes.IsChecked == true;
        _config.UseMobileUI = ChkMobileUi.IsChecked == true;
        _config.IsExclusiveFullscreen = CmbFullscreenMode.SelectedIndex == 1;
        _config.Priority = Math.Clamp(CmbPriority.SelectedIndex, 0, 5);
        _config.UseHDR = ChkHdr.IsChecked == true;
        _config.MinimizeToTray = ChkMinimizeToTray.IsChecked == true;
        _config.ExtremeLowUsage = ChkLowUsage.IsChecked == true;
        _config.SuspendLoad = ChkSuspendLoad.IsChecked == true;
        _configService.Save();
    }

    private void LitePlugin_Changed(object sender, RoutedEventArgs e)
    {
        if (_syncing)
            return;
        var lite = ChkLitePlugin.IsChecked == true;
        if (_config.UseLitePlugin == lite)
            return;

        _config.UseLitePlugin = lite;
        _configService.Save();
        _fufuManager.SetMode(lite);
        PluginSearch.Text = "";
        RebuildPluginCards();
        PluginScroll.ChangeView(null, 0, null, true);
        TxtStatus.Text = lite ? "已启用轻量版插件" : "已启用完整版插件";
    }

    private void Settings_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_syncing)
            return;
        if (int.TryParse(TxtResX.Text, out var x) && x is >= 200 and <= 7680)
            _config.CustomResX = x;
        if (int.TryParse(TxtResY.Text, out var y) && y is >= 200 and <= 4320)
            _config.CustomResY = y;
        if (int.TryParse(TxtMonitor.Text, out var monitor) && monitor is >= 1 and <= 100)
            _config.MonitorNum = monitor;
        _configService.Save();
    }

    private void AddCustomDll_Click(object sender, RoutedEventArgs e)
    {
        var path = NativeFileDialog.PickDll(null);
        if (string.IsNullOrWhiteSpace(path))
            return;
        if (_pluginManager.AddCustomDll(path))
        {
            ListDlls.ItemsSource = _pluginManager.Plugins;
            RebuildPluginCards();
            TxtStatus.Text = "已添加 DLL";
        }
    }

    private void RemoveDll_Click(object sender, RoutedEventArgs e)
    {
        if (ListDlls.SelectedItem is not PluginInfo plugin || !plugin.IsCustom)
        {
            TxtStatus.Text = "只能移除自定义 DLL";
            return;
        }
        _pluginManager.RemoveCustomDll(plugin);
        ListDlls.ItemsSource = _pluginManager.Plugins;
        RebuildPluginCards();
    }

    private void PluginSearch_TextChanged(AutoSuggestBox sender, AutoSuggestBoxTextChangedEventArgs args)
    {
        if (args.Reason != AutoSuggestionBoxTextChangeReason.UserInput)
            return;
        var results = BuildSearchResults(sender.Text);
        sender.ItemsSource = results;
        sender.IsSuggestionListOpen = results.Count > 0;
    }

    private void PluginSearch_SuggestionChosen(AutoSuggestBox sender, AutoSuggestBoxSuggestionChosenEventArgs args)
    {
        if (args.SelectedItem is SearchEntry entry)
            _ = NavigateToSearchResultAsync(entry);
    }

    private void PluginSearch_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
    {
        if (args.ChosenSuggestion is SearchEntry entry)
        {
            _ = NavigateToSearchResultAsync(entry);
            return;
        }
        var first = BuildSearchResults(args.QueryText).FirstOrDefault();
        if (first != null)
            _ = NavigateToSearchResultAsync(first);
    }

    private List<SearchEntry> BuildSearchResults(string query)
    {
        var results = new List<SearchEntry>();
        var text = query.Trim();
        if (text.Length == 0)
            return results;

        for (var i = 0; i < Cards.Count; i++)
        {
            if (Cards[i].SearchText.Contains(text, StringComparison.OrdinalIgnoreCase))
                results.Add(new SearchEntry
                {
                    Title = Cards[i].Title,
                    Kind = "plugin",
                    Index = i,
                    SearchText = Cards[i].SearchText
                });
        }

        var entries = new[]
        {
            new SearchEntry { Title = "游戏路径", Kind = "settings", Section = "path", SearchText = "游戏 路径" },
            new SearchEntry { Title = "启动选项", Kind = "settings", Section = "launch", SearchText = "启动 全屏 分辨率 边框" },
            new SearchEntry { Title = "进程与显示", Kind = "settings", Section = "process", SearchText = "优先级 HDR 托盘" },
            new SearchEntry { Title = "DLL 注入列表", Kind = "settings", Section = "dll", SearchText = "dll 注入 挂起" }
        };
        results.AddRange(entries.Where(e =>
            e.Title.Contains(text, StringComparison.OrdinalIgnoreCase) ||
            e.SearchText.Contains(text, StringComparison.OrdinalIgnoreCase)));
        return results;
    }

    private async Task NavigateToSearchResultAsync(SearchEntry entry)
    {
        if (entry.Kind == "plugin")
        {
            Nav.SelectedItem = NavPlugins;
            ShowPage("plugins");
            PluginSearch.Text = "";
            await Task.Delay(160);
            try
            {
                if (FindCardContainer(entry.Index) is { } element)
                {
                    element.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = true });
                    await Task.Delay(320);
                    HighlightElement(element);
                }
            }
            catch
            {
            }
            return;
        }

        Nav.SelectedItem = NavSettings;
        ShowPage("settings");
        PluginSearch.Text = "";
        await Task.Delay(160);
        FrameworkElement? target = entry.Section switch
        {
            "path" => SettingsPathCard,
            "launch" => SettingsLaunchCard,
            "process" => SettingsProcessCard,
            "dll" => SettingsDllCard,
            _ => null
        };
        if (target != null)
        {
            target.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = true });
            await Task.Delay(320);
            HighlightElement(target);
        }
    }

    private FrameworkElement? FindCardContainer(int index)
    {
        if (index < 0 || index >= Cards.Count)
            return null;
        return FindByDataContext(PluginItems, Cards[index]);
    }

    private static FrameworkElement? FindByDataContext(DependencyObject root, object data)
    {
        if (root is FrameworkElement element && ReferenceEquals(element.DataContext, data) &&
            element.ActualWidth > 0 && element.ActualHeight > 0)
            return element;
        var count = VisualTreeHelper.GetChildrenCount(root);
        for (var i = 0; i < count; i++)
        {
            var found = FindByDataContext(VisualTreeHelper.GetChild(root, i), data);
            if (found != null)
                return found;
        }
        return null;
    }

    private void HighlightElement(FrameworkElement target)
    {
        try
        {
            var point = target.TransformToVisual(HighlightCanvas)
                .TransformPoint(new Windows.Foundation.Point(0, 0));
            var width = target.ActualWidth;
            var height = target.ActualHeight;
            if (width <= 0 || height <= 0)
                return;

            Canvas.SetLeft(HighlightBorder, point.X);
            Canvas.SetTop(HighlightBorder, point.Y);
            HighlightBorder.Width = width;
            HighlightBorder.Height = height;
            Canvas.SetLeft(HighlightGlow, point.X - 4);
            Canvas.SetTop(HighlightGlow, point.Y - 4);
            HighlightGlow.Width = width + 8;
            HighlightGlow.Height = height + 8;
            HighlightBorder.Opacity = 1;
            HighlightGlow.Opacity = 0;
            HighlightBorder.Visibility = Visibility.Visible;
            HighlightGlow.Visibility = Visibility.Visible;

            var animation = new DoubleAnimationUsingKeyFrames();
            animation.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = TimeSpan.Zero, Value = 0 });
            animation.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = TimeSpan.FromMilliseconds(220), Value = 0.85 });
            animation.KeyFrames.Add(new LinearDoubleKeyFrame { KeyTime = TimeSpan.FromMilliseconds(1350), Value = 0 });
            Storyboard.SetTarget(animation, HighlightGlow);
            Storyboard.SetTargetProperty(animation, "Opacity");

            var fade = new DoubleAnimation
            {
                From = 1,
                To = 0,
                BeginTime = TimeSpan.FromMilliseconds(1100),
                Duration = TimeSpan.FromMilliseconds(280)
            };
            Storyboard.SetTarget(fade, HighlightBorder);
            Storyboard.SetTargetProperty(fade, "Opacity");

            var storyboard = new Storyboard();
            storyboard.Children.Add(animation);
            storyboard.Children.Add(fade);
            storyboard.Completed += (_, _) =>
            {
                HighlightBorder.Visibility = Visibility.Collapsed;
                HighlightGlow.Visibility = Visibility.Collapsed;
            };
            storyboard.Begin();
        }
        catch
        {
        }
    }

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hwnd, int index);

    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hwnd, int index, int value);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll")]
    private static extern IntPtr CreatePopupMenu();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool AppendMenuW(IntPtr hMenu, uint uFlags, UIntPtr uIDNewItem, string? lpNewItem);

    [DllImport("user32.dll")]
    private static extern bool DestroyMenu(IntPtr hMenu);

    [DllImport("user32.dll")]
    private static extern int TrackPopupMenuEx(IntPtr hMenu, uint uFlags, int x, int y,
        IntPtr hWnd, IntPtr lptpm);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT point);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern bool PostMessage(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("kernel32.dll")]
    private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr min, IntPtr max);
}

public sealed class SearchEntry
{
    public string Title { get; init; } = "";
    public string Kind { get; init; } = "";
    public int Index { get; init; }
    public string Section { get; init; } = "";
    public string SearchText { get; init; } = "";
    public override string ToString() => Title;
}
