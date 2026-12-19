using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using unlockfps_nc.Model;
using unlockfps_nc.Utility;

namespace unlockfps_nc.Service
{
    public class ProcessService
    {
        private readonly CancellationTokenSource _cts = new();
        private readonly object _pollLock = new();
        private bool _pollingStarted;
        private IntPtr _gameHandle = IntPtr.Zero;
        private int _gamePid = 0;
        private string? _authTicket;

        private readonly Config _config;
        private readonly IpcService _ipcService;
        private readonly IUserFeedback _feedback;

        public event EventHandler? GameStarted;
        public event EventHandler? GameExited;
        public event EventHandler? AutoCloseRequested;

        public ProcessService(ConfigService configService, IpcService ipcService, IUserFeedback feedback)
        {
            _config = configService.Config;
            _ipcService = ipcService;
            _feedback = feedback;
        }

        private void EnsurePollingStarted()
        {
            lock (_pollLock)
            {
                if (_pollingStarted)
                    return;

                _pollingStarted = true;
            }

            _ = Task.Run(UnlockerPoll, _cts.Token);
        }

        public bool StartGame(string? authTicket = null)
        {
            _authTicket = authTicket;
            if (!File.Exists(_config.GamePath)) {
                _feedback.ShowError(@"游戏路径无效。");
                return false;
            }

            if (IsGameRunning()) {
                _feedback.ShowError(@"游戏已经在运行中。");
                return false;
            }

            if (_gameHandle != IntPtr.Zero) {
                Native.CloseHandle(_gameHandle);
                _gameHandle = IntPtr.Zero;
            }

            if (_config.UseHDR) {
                var subKeyName = Path.GetFileName(_config.GamePath) == "YuanShen.exe" ? "原神" : "Genshin Impact";
                try {
                    using var key = Registry.CurrentUser.CreateSubKey($@"Software\miHoYo\{subKeyName}");
                    key.SetValue("WINDOWS_HDR_ON_h3132281285", 1);
                }
                catch(Exception e) {
                    _feedback.ShowError($@"启用 HDR 失败：{e.Message}");
                }
            }

            STARTUPINFO si = new();
            uint creationFlag = _config.SuspendLoad ? 4u : 0u;
            var gameFolder = Path.GetDirectoryName(_config.GamePath);

            if (!Native.CreateProcess(_config.GamePath, BuildCommandLine(), IntPtr.Zero, IntPtr.Zero, false, creationFlag, IntPtr.Zero, gameFolder, ref si, out var pi)) {
                _feedback.ShowError(
                    $@"创建游戏进程失败（{Marshal.GetLastWin32Error()}）{Environment.NewLine}{Marshal.GetLastPInvokeErrorMessage()}");
                return false;
            }

            if (!ProcessUtils.InjectDlls(pi.hProcess, _config.DllList)) {
                _feedback.ShowError(
                    $@"DLL 注入失败（{Marshal.GetLastWin32Error()}）{Environment.NewLine}{Marshal.GetLastPInvokeErrorMessage()}");
            }

            if (_config.SuspendLoad)
                Native.ResumeThread(pi.hThread);

            _gamePid = pi.dwProcessId;
            _gameHandle = pi.hProcess;

            // Prevent Windows 11 EcoQoS / power throttling from slowing the game
            // when it is no longer the foreground window. This is independent of
            // the launcher's optional "power save" feature.
            Native.DisablePowerThrottling(pi.hProcess);

            Native.CloseHandle(pi.hThread);
            EnsurePollingStarted();
            GameStarted?.Invoke(this, EventArgs.Empty);
            return true;
        }

        public bool ForceCloseGame()
        {
            if (!IsGameRunning())
                return false;

            try
            {
                using var process = Process.GetProcessById(_gamePid);
                process.Kill();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void OnFormClosing()
        {
            _cts.Cancel();
            Native.CloseHandle(_gameHandle);
        }

        public bool IsGameRunning()
        {
            if (_gameHandle == IntPtr.Zero)
                return false;

            if (!Native.GetExitCodeProcess(_gameHandle, out var exitCode))
                return false;

            return exitCode == 259; // STILL_ACTIVE
        }

        private async Task UnlockerPoll()
        {
            while (!_cts.IsCancellationRequested) {

                await Task.Delay(1000, _cts.Token);
                using var process = Process.GetProcesses()
                    .FirstOrDefault(x => x is { ProcessName: "GenshinImpact" } or { ProcessName: "YuanShen" });
                if (process == null)
                    continue;

                while (!ProcessUtils.IsWindowDrawing(process.MainWindowHandle) && !_cts.IsCancellationRequested)
                    await Task.Delay(1000, _cts.Token);

                if (!_ipcService.Start(process.Id))
                    return;

                while (!process.HasExited && !_cts.IsCancellationRequested) {
                    _ipcService.Update();
                    await Task.Delay(62, _cts.Token);
                }

                GameExited?.Invoke(this, EventArgs.Empty);

                if (_gameHandle != IntPtr.Zero && _config.AutoClose) {
                    AutoCloseRequested?.Invoke(this, EventArgs.Empty);
                }

                _ipcService.OnGameExit();
                await Task.Delay(5000, _cts.Token);
            }
        }

        private string BuildCommandLine()
        {
            string commandLine = $"{_config.GamePath} ";
            if (_config.PopupWindow)
                commandLine += "-popupwindow ";

            if (_config.UseCustomRes)
                commandLine += $"-screen-width {_config.CustomResX} -screen-height {_config.CustomResY} ";

            commandLine += $"-screen-fullscreen {(_config.Fullscreen ? 1 : 0)} ";
            if (_config.Fullscreen)
                commandLine += $"-window-mode {(_config.IsExclusiveFullscreen ? "exclusive" : "borderless")} ";

            commandLine += $"-monitor {_config.MonitorNum} ";
            commandLine += $"{_config.AdditionalCommandLine} ";
            if (!string.IsNullOrWhiteSpace(_authTicket))
                commandLine += $"login_auth_ticket={_authTicket} ";
            return commandLine;
        }

    }
}
