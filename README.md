# GenshinLauncher7.3 V3.1

**原生 WinUI 3 原神启动器 ·   多功能插件 

[![Windows](https://img.shields.io/badge/Windows-10%201809%2B%20x64-0078D4?logo=windows)](https://github.com/daoqishul/GenshinLauncher/releases/latest)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![WinUI 3](https://img.shields.io/badge/WinUI-3%20%2F%20Windows%20App%20SDK%202.7.2-2B579A)](https://learn.microsoft.com/windows/apps/winui/)

> 第三方工具，与 HoYoverse / miHoYo 无关联，未获官方授权。使用前请阅读 [免责声明](#免责声明)。

<img width="1106" height="614" alt="image" src="https://github.com/user-attachments/assets/818323ab-9f37-4c00-82b1-911b4d6b6bb3" />



## 这是什么

GenshinLauncher 是一个用 **C# / WinUI 3** 重写的原神第三方启动器。它不登录账号、不签到、不联网检查更新

1. 用你指定的原神可执行文件启动游戏；
2. 在启动时注入你选择的官方插件；
3. 把插件 `ini` 里的功能直接铺成可搜索、可点选的开关、数值、文本和热键设置。

整个应用只有一个固定大小的原生 WinUI 3 窗口，没有安装程序、没有账号体系、没有插件更新器。

## 当前版本

- **7.3V3.1** — 2027.1.1
- 发布包：Windows x64 便携版 ZIP（解压即用）

### 启动与设置

- 自动检测或手动选择 `YuanShen.exe` / `GenshinImpact.exe`
- UAC 提权启动（启动游戏需要管理员权限）
- 无边框窗口、全屏、自定义分辨率、移动端界面
- 独占 / 无边框全屏、显示器编号
- 游戏进程优先级、启动 HDR
- 关闭到托盘、挂起加载
- DLL 注入列表（原生 Win32 文件对话框选择自定义 DLL）
- 原生 WinUI 3 NavigationView 侧栏、Mica 背景、固定 1044×550 窗口
- 配置保存到
-  `%LOCALAPPDATA%\GenshinLauncher\fps_config.json`
运行要求：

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
- 发布包未签名；请从本官方仓库 Releases 下载ZIP，不要使用来源不明的重打包版本，如被来源不明的版本下载使用被盗号控制本人一概不负责。

## 关键词 / Keywords

`Genshin Impact`, `YuanShen`, `WinUI 3`, `.NET 10`, `FufuLauncher`, `UnlockerIsland`, `YuanShen-UnlockerLite`, `FPS unlock`, `portable launcher`, `原神启动器`, `帧率解锁`, `视场角`, `插件`, `轻量版`


##再次说明

1.本人不制作任何暴力插件，仅此优化游戏轻微体验请不要跳脸绿玩的玩家

2.后续更新和启动器插件功能都为个人研究开发，本人不参与任何行动或组织更不是前启动器的任何一名制作者

3.如被封号或者其它处罚行为本人概不负责重要的事情说三遍被封号或者其它处罚行为本人概不负责！被封号或者其它处罚行为本人概不负责！被封号或者其它处罚行为本人概不负责！

4.如果想要快一点的更新或者新功能请打lssuse或者给我打款QQ3772551524

5.如果原神制作组或玩家有必要时请联系邮箱3772551524@qq.com进行说明谢谢

6.现插件7.3都为前启动器FuFu一些功能我都进行了改动比如帧率可无视版本更新，合成台随地用
