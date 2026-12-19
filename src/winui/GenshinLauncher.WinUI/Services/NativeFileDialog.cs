using System.Runtime.InteropServices;
using System.Text;

namespace GenshinLauncher.WinUI.Services;

public static class NativeFileDialog
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct OPENFILENAME
    {
        public int lStructSize;
        public IntPtr hwndOwner;
        public IntPtr hInstance;
        public IntPtr lpstrFilter;
        public IntPtr lpstrCustomFilter;
        public int nMaxCustFilter;
        public int nFilterIndex;
        public IntPtr lpstrFile;
        public int nMaxFile;
        public IntPtr lpstrFileTitle;
        public int nMaxFileTitle;
        public string lpstrInitialDir;
        public string lpstrTitle;
        public int Flags;
        public short nFileOffset;
        public short nFileExtension;
        public string lpstrDefExt;
        public IntPtr lCustData;
        public IntPtr lpfnHook;
        public string lpTemplateName;
        public IntPtr pvReserved;
        public int dwReserved;
        public int FlagsEx;
    }

    [DllImport("comdlg32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool GetOpenFileNameW(ref OPENFILENAME ofn);

    private const int OFN_FILEMUSTEXIST = 0x00001000;
    private const int OFN_PATHMUSTEXIST = 0x00000800;
    private const int OFN_NOCHANGEDIR = 0x00000008;
    private const int OFN_EXPLORER = 0x00080000;
    private const int BufferChars = 2048;

    public static string? PickGame(string? initialPath)
    {
        var start = string.IsNullOrWhiteSpace(initialPath)
            ? ""
            : Path.GetDirectoryName(initialPath) ?? "";
        return PickFile("选择游戏程序",
            "游戏程序 (*.exe)\0YuanShen.exe;GenshinImpact.exe\0可执行文件 (*.exe)\0*.exe\0\0",
            "exe", start);
    }

    public static string? PickDll(string? initialPath)
    {
        var start = string.IsNullOrWhiteSpace(initialPath)
            ? ""
            : Path.GetDirectoryName(initialPath) ?? "";
        return PickFile("添加插件 DLL", "DLL (*.dll)\0*.dll\0\0", "dll", start);
    }

    private static string? PickFile(string title, string filter, string extension, string initialDir)
    {
        IntPtr fileBuffer = Marshal.AllocHGlobal(BufferChars * sizeof(char));
        byte[] filterBytes = Encoding.Unicode.GetBytes(filter);
        IntPtr filterBuffer = Marshal.AllocHGlobal(filterBytes.Length);
        try
        {
            for (int i = 0; i < BufferChars; i++)
                Marshal.WriteInt16(fileBuffer, i * sizeof(char), 0);
            Marshal.Copy(filterBytes, 0, filterBuffer, filterBytes.Length);

            var dialog = new OPENFILENAME
            {
                lStructSize = Marshal.SizeOf<OPENFILENAME>(),
                lpstrFilter = filterBuffer,
                nFilterIndex = 1,
                lpstrFile = fileBuffer,
                nMaxFile = BufferChars,
                lpstrTitle = title,
                Flags = OFN_FILEMUSTEXIST | OFN_PATHMUSTEXIST | OFN_NOCHANGEDIR | OFN_EXPLORER,
                lpstrDefExt = extension,
                lpstrInitialDir = initialDir
            };

            return GetOpenFileNameW(ref dialog)
                ? Marshal.PtrToStringUni(fileBuffer)
                : null;
        }
        finally
        {
            Marshal.FreeHGlobal(fileBuffer);
            Marshal.FreeHGlobal(filterBuffer);
        }
    }
}
