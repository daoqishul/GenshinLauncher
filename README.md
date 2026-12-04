# GenshinLauncher

> 一个面向 Windows 的《原神》第三方启动器：帧率解锁、插件注入、Fufu 扩展、账号同步与米游社签到，以及低占用托盘运行。
>
> A Windows launcher for Genshin Impact with FPS unlock, plugin injection, Fufu extras, account switching, Miyoushe check-in and a low-usage tray mode.

![Platform](https://img.shields.io/badge/platform-Windows%2010%20%2F%2011%20x64-0078D4)
![.NET](https://img.shields.io/badge/.NET-10%20Desktop-512BD4)
![UI](https://img.shields.io/badge/UI-WPF-5C2D91)
![Installer](https://img.shields.io/badge/installer-Inno%20Setup-2B579A)
![Language](https://img.shields.io/badge/UI-%E7%AE%80%E4%BD%93%E4%B8%AD%E6%96%87-red)

> [!WARNING]
> 本项目与 HoYoverse / miHoYo 没有任何关联。第三方注入、帧率解锁和插件修改可能违反游戏服务条款，存在账号被限制或封禁的风险。使用前请阅读 [免责声明](docs/免责声明.md)。本项目不提供任何账号、封禁或数据安全保证。

## 目录

- [这是什么](#这是什么)
- [界面截图](#界面截图)
- [功能](#功能)
- [系统要求](#系统要求)
- [安装](#安装)
- [使用说明](#使用说明)
- [账号与签到](#账号与签到)
- [低占用与高性能模式](#低占用与高性能模式)
- [日志与故障排查](#日志与故障排查)
- [兼容性说明](#兼容性说明)
- [来源与致谢](#来源与致谢)
- [免责声明](#免责声明)
- [文档索引](#文档索引)
- [关键词 / Keywords](#关键词--keywords)

## 这是什么

GenshinLauncher 是一个使用 **WPF + .NET 10** 重构的《原神》第三方启动器。它把以下功能集中在一个窗口中：

- 启动游戏、设置游戏路径、窗口模式、分辨率、显示器、HDR；
- 解锁帧率并修复“未开启节能模式却在后台降到 10 FPS”的问题；
- 5 个基础插件和 14 项 Fufu 扩展功能（全部在主页，不再弹独立窗口）；
- 米游社手机号/扫码登录、账号切换、游戏 SDK 登录绑定；
- 启动时自动签到，支持多个游戏；
- 深色/浅色跟随系统、托盘运行、低占用/高性能模式；
- 提供 Inno Setup 安装包，支持自定义目录、快捷方式和自动安装前置。

> 本仓库维护使用文档、免责声明、来源说明和项目展示；安装包与插件源码发布在 [Releases](https://github.com/daoqishul/GenshinLauncher/releases)。文档中的路径、版本号和日志字段对应 **1.0.1** 版本。

## 界面截图

### 主界面

![主界面](docs/images/main.png)

### 账号与签到

![账号与签到](docs/images/settings.png)

### 安装程序（深色模式）

![安装程序](docs/images/installer.png)

## 功能

### 启动与画面

- 自定义游戏路径（国服 `YuanShen.exe` / 国际服 `GenshinImpact.exe`）；
- 无边框窗口、独占全屏、自定义分辨率、显示器选择、HDR；
- 帧率上限调整，关闭解帧时恢复 60 FPS；
- 挂起加载注入，兼容部分需要提前载入的插件；
- 启动按钮带“正在启动 / 游戏正在打开 / 正在关闭”三态。

### 基础插件（5 个）

| 插件 | 作用 |
|---|---|
| RemoveTeamAnim | 移除队伍打开时的加载条 |
| HideUID | 隐藏右下角 UID |
| DisableCameraMove | 禁用大招动画镜头移动 |
| UseSystemCursor | 始终使用系统指针样式 |
| ClockSpeedup | 快速调整游戏内时间 |

### Fufu 扩展（14 项）

全部在主页直接操作，没有独立窗口：

- 隐藏草地 / 无差别隐藏草
- 禁用雾气
- 禁用下水遮罩
- 反角色虚化
- 禁用垂直同步
- 解帧防弹窗
- 游戏渲染精度调整
- 广角修改（FOV）
- 秘境内跳转地图
- 派蒙跟随
- 隐藏 ESC 资料页 UID
- 合成台重定向
- 隐藏任务横幅
- 移动端 UI 模式
- 镜头距离/偏移、自由视角、自动烹饪、自动探索派遣、彩虹伤害数字等

> 不同游戏版本对 Pattern / Offset 的兼容性不同。广角当前按 **游戏 7.2** 的偏移适配；游戏更新后可能需要更新。

### 账号与签到

- WebView2 打开官方米游社登录页，支持手机号验证码和扫码；
- 登录成功后自动读取 Cookie、自动关闭登录窗口并保存账号；
- 使用 Windows DPAPI（当前用户）加密保存游戏 SDK 登录数据和 Cookie；
- 可将当前游戏登录绑定到账号，选择账号后“应用并启动游戏”直接登录；
- 自动签到支持：原神、崩坏：星穹铁道、绝区零、崩坏3、崩坏学园2、未定事件簿；
- 启动启动器后自动签到，可关闭；
- 支持手动 Cookie 备用方式。

### 体验与性能

- 关闭窗口默认收起到托盘；
- 托盘右键：显示界面、**低占用模式**、退出；
- 低占用模式：关闭启动按钮呼吸动画、降低启动器优先级、隐藏时回收工作集；
- 高性能模式（默认，不勾选低占用）：动画更快、启动器优先级 `AboveNormal`；
- 深浅色外观跟随 Windows；
- 设置页整页滚轮、主页整页滚轮。

## 系统要求

| 项目 | 要求 |
|---|---|
| 操作系统 | Windows 10 1809+ / Windows 11，64 位 |
| 运行时 | **.NET 10 Desktop Runtime（x64）** |
| 登录组件 | **Microsoft Edge WebView2 Runtime**（Windows 11 通常自带） |
| 权限 | 管理员权限（UAC），插件注入/解帧需要 |
| 游戏 | 已安装国服或国际服《原神》 |
| 内存 | 建议 8 GB 以上；启动器本身约 100–250 MB |
| 磁盘 | 启动器约 7 MB；建议预留 200 MB 给运行时/日志 |
| 网络 | 登录、签到需要；离线可使用本地插件功能 |

详细安装步骤见 [安装与前置](docs/安装与前置.md)。

## 安装

### 使用安装包

安装包名称：

```text
GenshinLauncher_Setup_1.0.1.exe
```

下载：

**[GitHub Releases](https://github.com/daoqishul/GenshinLauncher/releases/latest)**

SHA256：

```text
395DDB2EB458DFBD36AE7B7B5326024F197D74F10A67FF87A5F76FC6A5D69A4F
```

安装流程：

1. 运行安装包，Windows 可能提示“未知发布者”（安装包未签名），选择“仍要运行”；
2. 阅读并接受许可协议；
3. 选择安装目录，默认 `C:\Program Files\GenshinLauncher`；
4. 选择快捷方式：
   - 创建桌面快捷方式（默认勾选）；
   - 创建开始菜单快捷方式（默认勾选）；
5. 选择是否自动下载并安装前置：
   - .NET 10 Desktop Runtime x64；
   - WebView2 Runtime；
   - 已安装的组件会自动跳过；
6. 安装完成后可勾选启动程序。

> 安装包仅包含主程序、5 个基础插件、FufuExtras 全部功能和默认 INI；不包含你的账号、Cookie、`fps_config.json`、测试插件或日志。

### 便携版

如果使用便携版，直接解压到非游戏目录并运行 `GenshinLauncher.exe`。首次启动会在程序目录生成 `fps_config.json` 和 `game_accounts.json`。

> 不要把启动器放进游戏安装目录；部分反作弊/更新器可能清理该目录。

## 使用说明

### 主页插件

- 顶部是 5 个基础插件卡片，勾选后写入对应 INI；
- 下方是 14 项 Fufu 功能；
- 基础插件和 Fufu 卡片在同一个滚动平面；
- **热启动**：游戏运行中切换开关、修改广角数字、渲染精度等，会重新读取 INI，无需重启游戏；
- 设置 → DLL 的“主页插件优先”会阻止同名额外 DLL 顶掉主页插件；
- 按住基础插件卡片移动约 6 px 可拖动排序。

### 广角 / 合成台 / 派蒙

- 广角：开启“启用广角修改”，填写数值，再进入游戏；
- 合成台：开启“重新定向合成台”，设置快捷键，在游戏前台按快捷键；
- 派蒙跟随：需要游戏当前版本仍兼容对应结构；若失效，查看 `Plugins\FufuExtras.log` 中的 `PaimonFollow` 行。

### 托盘

- 点击窗口关闭按钮默认最小化到托盘；
- 托盘图标右键：
  - 显示界面；
  - 低占用模式（勾选生效）；
  - 退出；
- 低占用模式也可以在“设置 → 常规”中切换。

## 账号与签到

### 登录

1. 设置 → 账号与签到；
2. 点击“手机号 / 扫码登录”；
3. 在 WebView2 页面使用手机号验证码或米游社 App 扫码；
4. 登录成功后窗口自动关闭并保存账号；
5. 如果自动识别失败，可点击一次“完成登录”，或使用手动 Cookie 备用方式。

### 绑定游戏登录

- 先正常登录游戏；
- 回到启动器，选择账号，点击“绑定当前游戏登录”；
- 之后选择该账号并“应用并启动游戏”，会写入对应的游戏 SDK 注册表值。

### 签到

- 勾选“启动 GenshinLauncher 后自动签到”；
- 或进入账号与签到，选择账号后点“签到选中”/“签到全部”；
- 签到依赖米游社 Cookie，Cookie 过期后需要重新登录。

### 数据与隐私

- Cookie 和游戏 SDK 数据使用 **DPAPI（CurrentUser）** 加密保存在本机；
- 启动器不会主动上传账号数据；
- 登录页和签到请求会访问米游社官方域名；
- 账号数据文件：程序目录下 `game_accounts.json`；
- 配置：程序目录下 `fps_config.json`；
- 备份/迁移时请一并复制这两个文件，并注意它们包含敏感登录信息。

## 低占用与高性能模式

| 模式 | 行为 |
|---|---|
| 高性能（默认，不勾选低占用） | 动画约 0.6 倍时长；启动按钮呼吸动画 520 ms；启动器优先级 `AboveNormal` |
| 低占用 | 关闭持续呼吸动画；过渡动画立即完成；优先级 `BelowNormal`；GC 批处理；收起到托盘后回收工作集 |

实测参考（不同机器会有差异）：

| 状态 | 工作集 |
|---|---:|
| 正常显示界面 | 约 150 MB |
| 低占用 + 收起到托盘 | 约 24 MB |
| 私有内存 | 约 110 MB |

> 低占用模式只降低启动器自身开销，不会降低游戏内帧率；游戏内帧率由解帧/插件控制。

## 日志与故障排查

| 文件 | 用途 |
|---|---|
| `injection.log` | 每个 DLL 是否注入成功 |
| `Plugins\FufuExtras.log` | FufuExtras 初始化、Hook、广角、合成台、派蒙状态 |
| `Plugins\*.log` | 各基础插件加载/Hook 状态 |

常见问题：

- **打不开 / 缺少 .NET**：安装 .NET 10 Desktop Runtime x64；
- **登录页空白**：安装 WebView2 Runtime；
- **游戏没有插件效果**：确认以管理员运行、游戏路径正确、查看 `injection.log`；
- **广角无效**：查看 `FufuExtras.log` 是否有 `hook pattern missing: ChangeFOV`；游戏大版本更新后偏移可能失效；
- **合成台快捷键无效**：确认功能已开启、快捷键不为“无”、设置窗口已关闭且游戏在前台；
- **派蒙跟随无效**：查看日志中的 `PaimonFollow` 行，结构变化时该功能需要适配；
- **SmartScreen 提示**：安装包未签名，确认来源后选择“仍要运行”。

更多见 [常见问题](docs/常见问题.md)。

## 兼容性说明

- 当前文档对应 **1.0.x**；
- 广角偏移按 **原神 7.2** 适配；
- 国际服/国服偏移不同，程序会按客户端类型选择；
- 游戏更新可能改变 Pattern / Offset，导致部分插件失效；
- 第三方插件（设置 → DLL 手动添加）不保证热切换或兼容性；
- 不要同时注入功能重复的插件，可能造成 Hook 冲突。

## 来源与致谢

本项目站在以下开源项目之上：

- [34736384/genshin-fps-unlock](https://github.com/34736384/genshin-fps-unlock) — 帧率解锁核心思路（MIT）；
- [FufuLauncher/FufuLauncher.UnlockerIsland](https://github.com/FufuLauncher/FufuLauncher.UnlockerIsland) — Fufu 插件与 Hook 实现（AGPL-3.0）；
- [CodeCubist/FufuLauncher](https://github.com/CodeCubist/FufuLauncher) — Fufu 启动器功能与配置参考（AGPL-3.0）；
- [z3lx/genshin-unlock](https://github.com/z3lx/genshin-unlock) — 游戏 7.2 FOV 函数偏移参考；
- Microsoft .NET / WPF / WebView2；
- Inno Setup — 安装包制作。

完整来源、许可证和再分发注意事项见 [来源与致谢](docs/来源与致谢.md)。

## 免责声明

- 本项目是第三方工具，**与 HoYoverse / miHoYo 无关联**，未获得官方授权；
- 注入、解帧、修改游戏行为可能违反服务条款，存在账号封禁、数据异常、游戏崩溃等风险；
- 使用本工具即表示你自行承担全部风险；
- 作者不对账号、设备、数据、时间或任何间接损失负责；
- 请勿将本工具用于商业代练、账号交易、外挂分发或其他违反法律法规的用途；
- 安装包未签名，请只从可信来源获取并自行校验 SHA256。

完整免责声明见 [免责声明](docs/免责声明.md)。

## 文档索引

- [安装与前置](docs/安装与前置.md)
- [使用说明](docs/使用说明.md)
- [账号与签到](docs/账号与签到.md)
- [常见问题](docs/常见问题.md)
- [来源与致谢](docs/来源与致谢.md)
- [免责声明](docs/免责声明.md)
- [更新日志](CHANGELOG.md)

## 关键词 / Keywords

`原神` `原神启动器` `帧率解锁` `FPS Unlocker` `Genshin Impact` `Genshin Impact Launcher` `miHoYo` `米游社签到` `FufuLauncher` `UnlockerIsland` `WPF` `.NET 10` `Windows` `插件注入` `DLL Injection` `游戏工具` `低占用` `托盘` `Inno Setup`

---

如果这个文档对你有帮助，欢迎 Star；使用前请先阅读免责声明。
