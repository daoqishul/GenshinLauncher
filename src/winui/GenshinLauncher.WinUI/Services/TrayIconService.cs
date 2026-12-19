using System.Runtime.InteropServices;

namespace GenshinLauncher.WinUI.Services;

/// <summary>
/// Native Windows notification-area icon. The context menu is a WinUI 3
/// MenuFlyout created by MainWindow, so this class only owns the shell icon.
/// </summary>
public sealed class TrayIconService : IDisposable
{
    private const int WM_APP = 0x8000;
    private const int WM_LBUTTONDBLCLK = 0x0203;
    private const int WM_RBUTTONUP = 0x0205;
    private const int WM_CONTEXTMENU = 0x007B;
    private const int CallbackMessage = WM_APP + 0x51;

    private const uint NIM_ADD = 0;
    private const uint NIM_DELETE = 2;
    private const uint NIF_MESSAGE = 0x01;
    private const uint NIF_ICON = 0x02;
    private const uint NIF_TIP = 0x04;
    private const uint LR_LOADFROMFILE = 0x0010;
    private const uint LR_DEFAULTSIZE = 0x0040;

    private readonly IntPtr _hwnd;
    private readonly IntPtr _icon;
    private readonly SubclassProc _subclassProc;
    private bool _added;
    private bool _disposed;

    public event EventHandler? ShowRequested;
    public event EventHandler? MenuRequested;

    public TrayIconService(IntPtr hwnd)
    {
        _hwnd = hwnd;
        var iconPath = Path.Combine(AppContext.BaseDirectory, "Assets", "icon.ico");
        _icon = LoadImage(IntPtr.Zero, iconPath, 1, 0, 0, LR_LOADFROMFILE | LR_DEFAULTSIZE);
        if (_icon == IntPtr.Zero)
            _icon = LoadIcon(IntPtr.Zero, (IntPtr)32512);

        _subclassProc = WndProc;
        SetWindowSubclass(_hwnd, _subclassProc, (UIntPtr)1, UIntPtr.Zero);

        var data = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = _hwnd,
            uID = 1,
            uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage = CallbackMessage,
            hIcon = _icon,
            szTip = "GenshinLauncher",
            szInfo = "",
            szInfoTitle = ""
        };
        Shell_NotifyIcon(NIM_ADD, ref data);
        _added = true;
    }

    private IntPtr WndProc(IntPtr hwnd, uint msg, IntPtr wParam, IntPtr lParam,
        UIntPtr uIdSubclass, UIntPtr dwRefData)
    {
        if (msg == CallbackMessage)
        {
            var evt = (int)(lParam.ToInt64() & 0xFFFF);
            if (evt == WM_LBUTTONDBLCLK)
            {
                ShowRequested?.Invoke(this, EventArgs.Empty);
                return IntPtr.Zero;
            }
            if (evt is WM_CONTEXTMENU or WM_RBUTTONUP)
            {
                MenuRequested?.Invoke(this, EventArgs.Empty);
                return IntPtr.Zero;
            }
        }
        return DefSubclassProc(hwnd, msg, wParam, lParam);
    }

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        try
        {
            if (_added)
            {
                var data = new NOTIFYICONDATA
                {
                    cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
                    hWnd = _hwnd,
                    uID = 1,
                    szTip = "",
                    szInfo = "",
                    szInfoTitle = ""
                };
                Shell_NotifyIcon(NIM_DELETE, ref data);
            }
            RemoveWindowSubclass(_hwnd, _subclassProc, (UIntPtr)1);
            DestroyIcon(_icon);
        }
        catch
        {
        }
    }

    private delegate IntPtr SubclassProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam,
        UIntPtr uIdSubclass, UIntPtr dwRefData);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NOTIFYICONDATA
    {
        public int cbSize;
        public IntPtr hWnd;
        public uint uID;
        public uint uFlags;
        public uint uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
        public uint dwState;
        public uint dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string szInfo;
        public uint uTimeoutOrVersion;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string szInfoTitle;
        public uint dwInfoFlags;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(uint message, ref NOTIFYICONDATA data);

    [DllImport("comctl32.dll")]
    private static extern bool SetWindowSubclass(IntPtr hWnd, SubclassProc callback,
        UIntPtr id, UIntPtr data);

    [DllImport("comctl32.dll")]
    private static extern bool RemoveWindowSubclass(IntPtr hWnd, SubclassProc callback, UIntPtr id);

    [DllImport("comctl32.dll")]
    private static extern IntPtr DefSubclassProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr LoadImage(IntPtr instance, string name, uint type,
        int cx, int cy, uint flags);

    [DllImport("user32.dll")]
    private static extern IntPtr LoadIcon(IntPtr instance, IntPtr name);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr icon);
}
