# 贡献指南

感谢你愿意改进 GenshinLauncher。当前主线是 WinUI 3 / .NET 10 的 3.7.x 版本。

## 提交 Issue

请尽量附上：

- Windows 版本和 x64/ARM64 架构；
- 使用的模式：完整版 / 轻量版；
- 复现步骤、期望行为和实际行为；
- 经过脱敏的截图或日志（删除用户名、UID、完整路径和任何凭证）。

不要在公开 Issue 中粘贴 Cookie、token、账号信息或可直接利用的安全细节；安全问题请按 [SECURITY.md](SECURITY.md) 私下报告。

## 提交 Pull Request

- 保持变更聚焦，说明动机和测试方式；
- 运行以下命令确认构建通过：

```powershell
dotnet build src/winui/GenshinLauncher.WinUI/GenshinLauncher.WinUI.csproj -c Release -p:Platform=x64
```

- 修改插件 UI 解析逻辑时，请同时验证完整版 `config.ini` 与轻量版 `Config.ini` 的开关、数值、文本和热键读写；
- 修改启动、注入或托盘行为时，请在 Windows 10/11 上说明验证结果；
- 不要重新加入账号签到、安装器、自动更新或未获许可的第三方二进制；
- 新增第三方代码或资源时，在 [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) 更新来源和许可证；
- 不要在仓库、日志或截图中提交个人配置、游戏账号数据或本地绝对路径。

## 许可

提交的代码按本仓库的 MIT 许可提供；文档按 CC BY-SA 4.0。第三方组件保留其原有许可。
