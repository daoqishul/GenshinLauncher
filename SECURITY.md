# 安全策略

## 报告问题

如果你发现安全问题（例如账号数据泄露、安装包被篡改、任意代码执行、依赖漏洞），请不要在公开 Issue 中贴出利用细节或真实账号数据。

请通过仓库 Issue 私下联系维护者，或使用 GitHub 的私密漏洞报告功能（如果仓库启用了 Security Advisories）。

## 敏感数据

本项目的以下文件包含敏感信息：

- `game_accounts.json`：DPAPI 加密的 Cookie / 游戏 SDK 数据；
- `fps_config.json`：可能包含游戏路径和账号相关配置；
- `injection.log` / `FufuExtras.log`：可能包含游戏路径、UID、DLL 路径；
- 截图：可能包含 UID、账号名、Cookie。

提交日志/截图前请脱敏：

- 删除 UID；
- 删除 Cookie、token、account_id；
- 删除本机用户名和完整路径（如无必要）；
- 不要上传 `game_accounts.json`。

## 安装包

- 安装包未签名，SmartScreen 可能警告；
- 只从可信来源下载；
- 使用发布页提供的 SHA256 校验；
- 不要运行“增强版”“破解版”或来源不明的重打包。

## 账号安全

- 不要在第三方网站输入米游社密码/验证码；
- 不要将 Cookie 发给他人；
- 不要使用他人账号；
- 发现异常登录时立即修改密码并检查设备。

## 依赖与更新

第三方组件（.NET、WebView2、Fufu 插件、Inno Setup）请保持更新。游戏版本更新后，Pattern/Offset 可能失效；不要为了“兼容”而从不明来源下载替换 DLL。
