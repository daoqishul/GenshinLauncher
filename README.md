# GenshinLauncher

**原生 WinUI 3 原神启动器 · 官方 Fufu 完整版 / 轻量版插件 · 便携版**

[![Windows](https://img.shields.io/badge/Windows-10%201809%2B%20x64-0078D4?logo=windows)](https://github.com/daoqishul/GenshinLauncher/releases/latest)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![WinUI 3](https://img.shields.io/badge/WinUI-3%20%2F%20Windows%20App%20SDK%202.7.2-2B579A)](https://learn.microsoft.com/windows/apps/winui/)

> 第三方工具，与 HoYoverse / miHoYo 无关联，未获官方授权。使用前请阅读 [免责声明](#免责声明)。

![GenshinLauncher 完整版插件页](docs/images/plugins-full.png)

## 这是什么

GenshinLauncher 是一个用 **C# / WinUI 3** 重写的原神第三方启动器。它不登录账号、不签到、不联网检查更新，只做三件事：

1. 用你指定的原神可执行文件启动游戏；
2. 在启动时注入你选择的官方插件；
3. 把插件 `ini` 里的功能直接铺成可搜索、可点选的开关、数值、文本和热键设置。

整个应用只有一个固定大小的原生 WinUI 3 窗口，没有安装程序、没有账号体系、没有插件更新器。

## 当前版本

- **3.7.0** — 2026-12-19
- 发布包：Windows x64 便携版 ZIP（解压即用）
- 插件：完整版 **FufuLauncher.UnlockerIsland 1.7.3**（游戏 7.3）+ 轻量版 **YuanShen-UnlockerLite 7.2.2**
- 详细变更见 [CHANGELOG.md](CHANGELOG.md)

## 功能

### 插件页

- 读取完整版 `Plugins/config.ini` 的全部配置段，自动生成 **62 个功能项**（除 `General`、`DEV` 元数据段）。
- 支持的 INI 类型：
  - `bool` — 开关
  - `int` / `float` — 数值输入框
  - `string` — 文本输入框（可解析为数字时自动用数值框）
  - `key` — 热键下拉选择
- 所有修改都直接写回 `Value`，由插件自身热重载配置，不存在第二份功能配置。
- 本地搜索：输入插件名、帧率、设置关键词可以定位到卡片，并自动滚动、发光高亮。
- 设置页有 **插件模式 → 启用轻量版插件** 开关：
  - 关闭（默认）：只显示并注入完整版 Fufu 插件；
  - 启用：只显示并注入 `YuanShen-UnlockerLite`，只列出轻量版的 8 个功能，同时隐藏“自定义 DLL”入口；
  - 两个插件的 DLL 与配置文件分别保存在独立目录，注入列表始终只保留其中一个。
- 完整版模式下保留“自定义 DLL”入口；轻量版模式下不显示。旧版基础插件不再单独分发，它们的功能已包含在完整版插件的 INI 中。
- **没有检查更新、自动检查、版本比较、源码下载或插件自动更新功能。**

| 完整版（62 项） | 轻量版（8 项） |
| --- | --- |
| ![完整版](docs/images/plugins-full.png) | ![轻量版](docs/images/plugins-lite.png) |

### 启动与设置

- 自动检测或手动选择 `YuanShen.exe` / `GenshinImpact.exe`
- UAC 提权启动（启动游戏需要管理员权限）
- 无边框窗口、全屏、自定义分辨率、移动端界面
- 独占 / 无边框全屏、显示器编号
- 游戏进程优先级、启动 HDR
- 关闭到托盘、挂起加载
- DLL 注入列表（原生 Win32 文件对话框选择自定义 DLL）
- 原生 WinUI 3 NavigationView 侧栏、Mica 背景、固定 1044×550 窗口
- 配置保存到 `%LOCALAPPDATA%\GenshinLauncher\fps_config.json`

### 托盘与极低占用模式

- 关闭主窗口默认隐藏到托盘
- 原生 Win32 托盘菜单，跟随系统深浅色：
  - 启动游戏
  - 插件勾选（与插件页卡片同步）
  - 极低占用模式
  - 退出
- **极低占用模式**：隐藏窗口，把进程优先级降为 Idle，回收工作集；可从托盘菜单或设置页切换。

### 已移除的旧功能

- 账号登录、Cookie、签到、扫码、米游社登录
- WPF 版本的安装程序、自动下载运行库、旧版基础插件 DLL
- 插件更新检查 / 自动更新 / 上游源码下载与缓存
- 个性化主题、主题色、字体等旧设置

> 旧版本 (`v1.0.0` / `v1.0.1`) 的 Release 保留在 GitHub 发布历史中，仅作为历史记录；当前 `3.7.0` 源码与便携包不再包含上述已移除功能。

## 下载

前往 [Releases](https://github.com/daoqishul/GenshinLauncher/releases/latest) 下载最新便携版。

发布资产：

- `GenshinLauncher_v3.7.0_win-x64_portable.zip` — 便携版，解压到任意目录
- `GenshinLauncher_v3.7.0_win-x64_portable.zip.sha256` — SHA-256 校验文件

发布包未签名，SmartScreen 可能提示。请只从本仓库 Releases 下载，并使用 SHA-256 校验。

## 运行要求

- Windows 10 1809 及以上 / Windows 11，x64
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)
- 启动游戏需要管理员权限（应用会请求 UAC）
- Windows App SDK 运行时已随包自包含，无需另行安装
- 不需要安装程序

首次运行会在 `%LOCALAPPDATA%\GenshinLauncher\` 创建配置。应用本身不访问网络；完整版插件可能会自行写入日志或访问其所需资源。

## 从源码构建

环境：Windows 10/11 x64、[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)、可访问 NuGet。

```powershell
# 构建
dotnet build src/winui/GenshinLauncher.WinUI/GenshinLauncher.WinUI.csproj -c Release -p:Platform=x64

# 发布（Windows App SDK 自包含、.NET 框架依赖）
dotnet publish src/winui/GenshinLauncher.WinUI/GenshinLauncher.WinUI.csproj -c Release -r win-x64 -p:Platform=x64 --self-contained false
```

发布输出目录：

```text
src/winui/GenshinLauncher.WinUI/bin/x64/Release/net10.0-windows10.0.19041.0/win-x64/publish/
```

发布命令会自动把以下插件复制到 `Plugins/`：

```text
src/wpf/Launcher.App/Plugins/FufuLauncher.UnlockerIsland.dll
src/wpf/Launcher.App/Plugins/config.ini
src/wpf/Launcher.App/Plugins/YuanShen-UnlockerLite/YuanShen-UnlockerLite.dll
src/wpf/Launcher.App/Plugins/YuanShen-UnlockerLite/Config.ini
```

无需安装 Visual Studio 或 Windows SDK；NuGet 会还原 Windows App SDK 2.7.2 和构建工具。若需要调试或修改 WinUI XAML，建议使用 Visual Studio 2022 17.14+ 并安装 Windows 应用开发工作负载。

## 仓库结构

```text
src/
  winui/GenshinLauncher.WinUI/      WinUI 3 启动器源码
  wpf/Launcher.Core/                启动、注入、配置、IPC 等共享核心
  wpf/Launcher.App/Plugins/         随包分发的完整版 / 轻量版插件
third_party/
  FufuLauncher.UnlockerIsland/      上游 AGPL-3.0 源码快照（4955579，游戏 7.3）
docs/images/                        README 截图
CHANGELOG.md / CONTRIBUTING.md / SECURITY.md / THIRD_PARTY_NOTICES.md
```

`src/wpf/Launcher.App/` 中只有 `Plugins/` 是构建所需内容；旧 WPF 界面源码不再随当前版本维护。

## 插件配置格式

完整版与轻量版都使用相同的 INI 元数据格式，启动器只依赖配置段自身的信息，不维护硬编码功能表：

```ini
[TargetFps]
Name = 目标帧率
Type = int
Value = 120
```

- 启动器读取 `Name`、`Type`、`Value`
- 跳过 `[General]` 和 `[DEV]` 两个元数据段
- 启动器只改对应段的 `Value`，保留 `Name`、`Type`、`help` 和原有顺序
- 插件会观察配置文件变化并热读取
- 完整版 / 轻量版分别位于：
  - `Plugins/config.ini`
  - `Plugins/YuanShen-UnlockerLite/Config.ini`

## 已知限制

- 游戏版本更新可能让插件 Hook / Pattern 失效；本发布包不会自动更新插件。
- 当前完整版适配游戏 7.3；轻量版版本信息见其 `Config.ini`（7.2.2）。
- 发布包仅完成构建、界面、配置读写和模式切换验证，未对每个 Hook 做游戏内回归。
- 自定义 DLL 的兼容性由 DLL 作者和用户自行负责。
- 发布包未签名；发行资产如与 Releases 的 SHA-256 不一致请勿使用。
- 轻量版插件只提供二进制和配置，没有随附源码；详见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。

## 来源与许可

- 本项目**自己的源代码**采用 [MIT License](LICENSE.md)；文档与截图采用 CC BY-SA 4.0。
- 完整版插件 **FufuLauncher.UnlockerIsland** 来自 [FufuLauncher/FufuLauncher.UnlockerIsland](https://github.com/FufuLauncher/FufuLauncher.UnlockerIsland)，采用 **AGPL-3.0**。本仓库 `third_party/FufuLauncher.UnlockerIsland/` 保存了上游 `4955579`（2026-12-15，游戏 7.3）源码快照及其 `LICENSE`。
- 轻量版插件 **YuanShen-UnlockerLite** 的作者与版本信息来自其 `Config.ini`（ChengChe-yi / 7.2.2）；随用户提供的发布材料分发，本项目未获得额外授权声明，也未随附其源码。其权利归原作者所有。
- 帧率解锁核心思路参考 [34736384/genshin-fps-unlock](https://github.com/34736384/genshin-fps-unlock)（MIT）。
- 界面与运行时：Microsoft WinUI 3、Windows App SDK、.NET。

完整说明见 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md)。

## 免责声明

- 本项目是第三方工具，与 HoYoverse / miHoYo 无关联，也未获其授权或背书。
- 注入、解帧、修改视场角或修改游戏行为可能违反游戏服务条款，存在账号封禁、游戏崩溃、数据异常等风险。是否使用及由此产生的后果由你自行承担。
- 作者不对账号、设备、数据、时间或任何间接损失负责。
- 请勿用于商业代练、账号交易、外挂分发或其他违法违规用途。
- 发布包未签名；请从本仓库 Releases 下载并校验 SHA-256，不要使用来源不明的重打包版本。

## 关键词 / Keywords

`Genshin Impact`, `YuanShen`, `WinUI 3`, `.NET 10`, `FufuLauncher`, `UnlockerIsland`, `YuanShen-UnlockerLite`, `FPS unlock`, `portable launcher`, `原神启动器`, `帧率解锁`, `视场角`, `插件`, `轻量版`
