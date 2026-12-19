# 安全策略

## 报告问题

如果你发现安全问题（例如权限提升、任意代码执行、发布包被篡改、依赖漏洞），请不要在公开 Issue 中贴出可直接利用的细节或任何个人数据。请使用本仓库 GitHub 的 **Security → Report a vulnerability**（私密漏洞报告）功能联系维护者。

## 数据与日志

当前版本不提供账号登录或签到，不会主动收集或上传账号数据。请注意：

- `%LOCALAPPDATA%\GenshinLauncher\fps_config.json` 保存本机路径和界面设置；
- 插件目录下的 `*.log`（如 `heartbeat.log`、`injection.log`）可能包含游戏路径、DLL 路径等信息；
- 截图可能显示 Windows 用户名、游戏路径等内容。

提交 Issue、日志或截图前请脱敏：删除 UID、用户名、完整路径、Cookie、token 等敏感信息。不要上传自己的运行时配置或日志。

## 发布包

- 发布包未签名，SmartScreen 可能提示；
- 只从本仓库 Releases 下载，并核对发布页提供的 SHA-256；
- 不要运行来自“增强版”“破解版”或来源不明的重打包版本；
- 应用本身不包含自动更新功能，请自行留意官方发布记录。

## 第三方插件

- 完整版 `FufuLauncher.UnlockerIsland.dll` 和轻量版 `YuanShen-UnlockerLite.dll` 是独立第三方组件，行为、兼容性和许可由各自作者决定；
- 游戏版本更新后 Hook / Pattern 可能失效。不要为了“兼容”而从不明来源下载替换 DLL；
- 自定义 DLL 由用户自行添加，风险由用户承担。
