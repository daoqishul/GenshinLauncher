# 第三方组件与许可说明

本文件汇总本仓库再分发的第三方插件和参考项目。项目自己的源代码采用 MIT，文档采用 CC BY-SA 4.0，详见 [LICENSE.md](LICENSE.md)。

## 1. FufuLauncher.UnlockerIsland（完整版插件）

- 上游仓库：<https://github.com/FufuLauncher/FufuLauncher.UnlockerIsland>
- 许可证：**GNU Affero General Public License v3.0 (AGPL-3.0)**
- 随包二进制：`src/wpf/Launcher.App/Plugins/FufuLauncher.UnlockerIsland.dll`
- 配置文件：`src/wpf/Launcher.App/Plugins/config.ini`
- 二进制版本信息：1.7.3（游戏 7.3；Config.ini 元数据：`Version = 1.7.3`）
- 本仓库保存的对应上游源码快照：`third_party/FufuLauncher.UnlockerIsland/`
  - 上游提交：`4955579d4a9e5211b694966e69f0dfd9bba8ed0c`（2026-12-15，游戏 7.3 适配）
  - 许可证全文：`third_party/FufuLauncher.UnlockerIsland/LICENSE`

上游源码按 AGPL-3.0 提供；如果重新分发二进制，请同时遵守 AGPL-3.0 的源码提供义务及对应上游版本要求。本项目的启动器源码采用 MIT，不改变 AGPL 组件的许可。

## 2. YuanShen-UnlockerLite（轻量版插件）

- 随包二进制：`src/wpf/Launcher.App/Plugins/YuanShen-UnlockerLite/YuanShen-UnlockerLite.dll`
- 配置：`src/wpf/Launcher.App/Plugins/YuanShen-UnlockerLite/Config.ini`
- 元数据：`Name = YuanShen-UnlockerLite`，`Developer = ChengChe-yi`，`Version = 7.2.2`
- 材料中只提供了二进制和配置，没有提供源码或许可证文件；本项目不对该插件授予额外许可，其版权归原作者所有。
- 如需再分发或将其用于商业用途，请向原作者确认许可条款。

## 3. 参考项目

- [34736384/genshin-fps-unlock](https://github.com/34736384/genshin-fps-unlock) — 帧率解锁核心思路（MIT）；早期版本曾参考该项目，当前启动器核心使用自实现 / 自维护源码。
- [FufuLauncher/FufuLauncher.UnlockerIsland](https://github.com/FufuLauncher/FufuLauncher.UnlockerIsland) — 插件与 Hook 实现（AGPL-3.0）。
- 早期版本文档参考过 [CodeCubist/FufuLauncher](https://github.com/CodeCubist/FufuLauncher) 和 [z3lx/genshin-unlock](https://github.com/z3lx/genshin-unlock)；当前代码不包含它们的源代码。
- Microsoft WinUI 3、Windows App SDK 和 .NET — 按 Microsoft 原有许可分发。NuGet 包在还原时由 NuGet 获取，不在本仓库内再分发。

## 4. 旧版本

Git 历史中的 `v1.0.0`、`v1.0.1` 是旧 WPF 版本文档和安装包的发布记录；它们包含的功能、账号/签到代码和安装器不再属于当前版本。本仓库当前分支只维护 3.7.0 的 WinUI 3 实现。
