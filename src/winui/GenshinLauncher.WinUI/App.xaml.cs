using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using FpsUnlocker.App.Features;
using FpsUnlocker.Core;
using GenshinLauncher.WinUI.Services;
using Microsoft.UI.Xaml;
using unlockfps_nc.Service;

namespace GenshinLauncher.WinUI;

public partial class App : Application, IUserFeedback
{
    private readonly Mutex _mutex;
    private readonly bool _ownsMutex;
    private ConfigService? _configService;
    private IpcService? _ipcService;
    private ProcessService? _processService;
    private PluginManager? _pluginManager;
    private FufuExtrasManager? _fufuExtrasManager;
    private MainWindow? _mainWindow;

    public App()
    {
        InitializeComponent();
        NativeDarkMode.Initialize(NativeDarkMode.IsSystemDark());
        _mutex = new Mutex(true, @"Global\GenshinFpsLauncherWinUI-6D2A2D13", out _ownsMutex);

        UnhandledException += (_, e) =>
        {
            Log(e.Exception?.ToString() ?? e.Message);
            e.Handled = true;
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            Log(e.ExceptionObject?.ToString() ?? "Unhandled exception");
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        if (!_ownsMutex)
        {
            ShowMessage("启动器已在运行。", "GenshinLauncher", NativeMessageBox.IconInformation);
            Exit();
            return;
        }

        var cli = Environment.GetCommandLineArgs();
        if (!IsAdministrator() && !cli.Contains("--no-admin", StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = Environment.ProcessPath!,
                    UseShellExecute = true,
                    Verb = "runas"
                });
            }
            catch
            {
                // UAC cancelled.
            }
            Exit();
            return;
        }

        try
        {
            _configService = new ConfigService();
            _pluginManager = new PluginManager(_configService);
            _pluginManager.Initialize();
            _fufuExtrasManager = new FufuExtrasManager(_configService);
            _fufuExtrasManager.Initialize();
            _ipcService = new IpcService(_configService, this);
            _processService = new ProcessService(_configService, _ipcService, this);
            CoreLog.ErrorSink = ShowError;

            _processService.AutoCloseRequested += (_, _) =>
                _mainWindow?.DispatcherQueue.TryEnqueue(() => _mainWindow?.CloseForApplicationExit());

            _mainWindow = new MainWindow(_configService, _processService, _pluginManager, _fufuExtrasManager);
            _mainWindow.Activate();
        }
        catch (Exception ex)
        {
            Log(ex.ToString());
            ShowError("启动失败：" + ex.Message);
            Exit();
        }
    }

    public void ShutdownServices()
    {
        _processService?.OnFormClosing();
        _ipcService?.Dispose();
        _configService?.Save();
    }

    public void ShowError(string message)
    {
        if (_mainWindow is { } window)
        {
            window.DispatcherQueue.TryEnqueue(() =>
                ShowMessage(message, "错误", NativeMessageBox.IconError));
            return;
        }
        ShowMessage(message, "错误", NativeMessageBox.IconError);
    }

    public void ShowInfo(string message)
    {
        if (_mainWindow is { } window)
        {
            window.DispatcherQueue.TryEnqueue(() =>
                ShowMessage(message, "GenshinLauncher", NativeMessageBox.IconInformation));
            return;
        }
        ShowMessage(message, "GenshinLauncher", NativeMessageBox.IconInformation);
    }

    private static bool IsAdministrator()
    {
        using var identity = WindowsIdentity.GetCurrent();
        return new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator);
    }

    private static void ShowMessage(string message, string title, uint icon)
    {
        try
        {
            MessageBoxW(IntPtr.Zero, message, title, icon | 0x00000000);
        }
        catch
        {
        }
    }

    private static void Log(string text)
    {
        try
        {
            File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "startup_error.log"), text);
        }
        catch
        {
        }
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

    private static class NativeMessageBox
    {
        public const uint IconError = 0x10;
        public const uint IconInformation = 0x40;
    }
}
