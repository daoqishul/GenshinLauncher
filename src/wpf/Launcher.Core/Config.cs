using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace unlockfps_nc.Model
{
    public class Config
    {
        public string GamePath { get; set; } = "";

        public bool AutoStart { get; set; }
        public bool AutoClose { get; set; }
        public bool PopupWindow { get; set; }
        public bool Fullscreen { get; set; } = true;
        public bool UseCustomRes { get; set; }
        public bool IsExclusiveFullscreen { get; set; }
        public bool StartMinimized { get; set; }
        public bool CloseToTray { get; set; } = true;
        public bool LowUsageMode { get; set; }
        public bool AutoCheckinOnStart { get; set; } = true;
        public bool HomePluginPriority { get; set; } = true;
        public bool UsePowerSave { get; set; }
        public bool SuspendLoad { get; set; }
        public bool UseMobileUI { get; set; }
        public bool UseHDR { get; set; }

        public string UiTheme { get; set; } = "System";
        public string UiAccent { get; set; } = "#2563EB";
        public string UiFont { get; set; } = "Segoe UI Variable";
        public string UiAnimation { get; set; } = "Normal";
        public string UiMaterial { get; set; } = "Default";
        public string PluginLayout { get; set; } = "Categorized";
        public double PluginCardWidth { get; set; } = 272;
        public Dictionary<string, double> CardWidths { get; set; } = new();
        public Dictionary<string, string> FufuGroupOverrides { get; set; } = new();
        public List<string> FufuOrder { get; set; } = new();
        public List<string> HomeCardOrder { get; set; } = new();
        public string ActiveAccountId { get; set; } = "";
        public bool MinimizeToTray { get; set; } = true;
        public bool ExtremeLowUsage { get; set; } = false;
        public bool UseLitePlugin { get; set; } = false;

        public int FPSTarget { get; set; } = 120;
        public bool FpsUnlockEnabled { get; set; } = true;
        public int CustomResX { get; set; } = 1920;
        public int CustomResY { get; set; } = 1080;
        public int MonitorNum { get; set; } = 1;
        public int Priority { get; set; } = 3;
        public string AdditionalCommandLine { get; set; } = "";

        public long LastVersionNotify { get; set; } = 0;

        public List<string> DllList { get; set; } = new();

        public List<string> PluginOrder { get; set; } = new();
    }
}
