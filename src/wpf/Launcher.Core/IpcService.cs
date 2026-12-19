using System;
using System.Collections.Generic;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using unlockfps_nc.Utility;

namespace unlockfps_nc.Service
{
    public enum IpcStatus
    {
        None = 0,
        Error,
        Ready
    }

    [StructLayout(LayoutKind.Sequential, Pack = 8)]
    public struct IpcData
    {
        public IpcStatus Status;
        public int Framerate;

        // Keep these as one byte each. UnlockerStub uses native bool fields,
        // which are one byte, so a managed bool here would shift UseMobileUI.
        public byte PowerSave;
        public byte UseMobileUI;
    }

    public class IpcService(ConfigService configService, IUserFeedback feedback) : IDisposable
    {
        private MemoryMappedFile? _sharedMemory = null;
        private MemoryMappedViewAccessor? _sharedMemoryAccessor = null;
        private string _stubPath = string.Empty;
        private ModuleGuard _stubModule = IntPtr.Zero;
        private IntPtr _wndHook = IntPtr.Zero;

        public bool Start(int processId)
        {
            _sharedMemory ??= MemoryMappedFile.CreateOrOpen(@"Global\2DE95FDC-6AB7-4593-BFE6-760DD4AB422B", 4096, MemoryMappedFileAccess.ReadWrite);
            _sharedMemoryAccessor ??= _sharedMemory.CreateViewAccessor();
            if (_sharedMemoryAccessor == null) {
                feedback.ShowError(@"创建共享内存失败。");
                return false;
            }

            Update();

            _sharedMemoryAccessor.Read(0, out IpcData ipcData);
            if (ipcData.Status == IpcStatus.Ready)
                return true;
            if (ipcData.Status == IpcStatus.Error)
                return false;

            _stubPath = GetUnlockerStubPath();
            _stubModule = Native.LoadLibrary(_stubPath);
            if (_stubModule == IntPtr.Zero)
            {
                string errorMessage = $@"加载解锁模块失败：{Marshal.GetLastWin32Error()}{Environment.NewLine}{Marshal.GetLastPInvokeErrorMessage()}";
                feedback.ShowError(errorMessage);
                return false;
            }

            var stubWndProc = Native.GetProcAddress(_stubModule, "WndProc");
            var targetWindow = ProcessUtils.GetWindowFromProcessId(processId);
            var threadId = Native.GetWindowThreadProcessId(targetWindow, out uint _);

            _wndHook = Native.SetWindowsHookEx(3, stubWndProc, _stubModule, threadId);
            if (_wndHook == IntPtr.Zero)
            {
                string errorMessage = $@"设置窗口钩子失败：{Marshal.GetLastWin32Error()}{Environment.NewLine}{Marshal.GetLastPInvokeErrorMessage()}";
                feedback.ShowError(errorMessage);
                return false;
            }

            if (!Native.PostThreadMessage(threadId, 0, IntPtr.Zero, IntPtr.Zero))
            {
                string errorMessage = $@"发送线程消息失败：{Marshal.GetLastWin32Error()}{Environment.NewLine}{Marshal.GetLastPInvokeErrorMessage()}";
                feedback.ShowError(errorMessage);
                return false;
            }

            int retryCount = 0;
            while (true) {
                _sharedMemoryAccessor.Read(0, out ipcData);

                if (ipcData.Status == IpcStatus.Ready)
                    break;

                if (ipcData.Status == IpcStatus.Error)
                    return false;

                if (retryCount >= 20) {
                    feedback.ShowError(@"启动解锁器失败。");
                    return false;
                }

                retryCount++;
                Task.Delay(1000).Wait();
            }

            return true;
        }

        public void OnGameExit()
        {
            var ipcData = new IpcData
            {
                Status = IpcStatus.None,
            };

            _sharedMemoryAccessor?.Write(0, ref ipcData);
        }

        public void Update()
        {
            var ipcData = new IpcData
            {
                Framerate = configService.Config.FpsUnlockEnabled
                    ? configService.Config.FPSTarget
                    : 60,
                PowerSave = configService.Config.UsePowerSave ? (byte)1 : (byte)0,
                UseMobileUI = configService.Config.UseMobileUI ? (byte)1 : (byte)0,
            };

            _sharedMemoryAccessor?.Write(0, ref ipcData);
        }

        private string GetUnlockerStubPath()
        {
            var assembly = Assembly.GetExecutingAssembly();
            using var stream = assembly.GetManifestResourceStream("unlockfps_nc.Resources.UnlockerStub.dll");

            var filePath = Path.Combine(AppContext.BaseDirectory, "UnlockerStub.dll");

            try {
                using var fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
                stream.CopyTo(fileStream);
            }
            catch (Exception) { }

            return filePath;
        }

        public void Dispose()
        {
            _sharedMemoryAccessor?.Dispose();
            _sharedMemory?.Dispose();
            _stubModule.Dispose();
        }
    }
}
