# Capstone Release Review（第七周）

这是一个基于 **ASP.NET Core MVC / .NET 10** 的项目交付检查门户，用于展示第七周任务中的测试计划、调试记录、Production 安全配置、Release 发布步骤和演示安排。

> 当前仓库是 MVC 基础项目。Identity、真实业务 CRUD、数据库和文件上传应接入第 1–6 周业务模块后，再执行测试报告中的对应场景；页面不会伪造未接入的功能结果。

## 系统要求

- .NET 10 SDK
- Windows、Linux 或 macOS
- Visual Studio Community 2026，或 PowerShell/终端
- 如果部署到 IIS：安装对应 .NET 10 Hosting Bundle（包含 ASP.NET Core Module）

## 本地运行

```powershell
dotnet restore
dotnet run
```

浏览器打开启动日志中的 HTTPS 地址。开发环境使用 `appsettings.Development.json`，不要把真实密钥写入提交文件。

## 配置与密钥

`appsettings.Production.json` 只保存非敏感设置。Connection string、密码、签名密钥等必须通过环境变量、服务器配置或 Secret Manager 提供。例如：

```powershell
$env:ConnectionStrings__DefaultConnection = "<server-provided-value>"
dotnet run --environment Production
```

不要将真实值放入 `appsettings.json`、README、截图或 Git 历史。若敏感值曾经提交，必须立即轮换并清理历史，而不是只删除当前文件。

## 数据库发布顺序

1. 发布前为生产数据库创建并验证备份。
2. 在预发布/测试环境先执行迁移并验证数据。
3. 安排维护窗口，记录当前版本和回滚点。
4. 应用 Release 包，再按项目约定执行一次性迁移。
5. 运行 smoke test；失败时停止扩散并恢复备份/上一版本。

不要在每一个 HTTP 请求中自动迁移数据库。迁移应作为可审计的部署步骤执行。

## 测试与调试

完整的 12 个测试场景位于 **测试报告** 页面，覆盖注册、登录、角色权限、CRUD、验证、搜索、分页、文件上传、Production 错误和 Release 启动。实际执行时填写“实际结果、执行人、时间和证据链接”。

调试问题时使用 Breakpoint、Step Over/Into、Watch、Call Stack 和 `ILogger<T>`。Production 只返回简短错误页面，技术细节通过日志和 RequestId 追踪。

## Release 发布

```powershell
dotnet publish -c Release -o ./publish
dotnet ./publish/作业7.dll --environment Production
```

在独立环境启动发布目录后，重新执行首页、登录、权限、CRUD、搜索、分页和文件上传的 smoke test。`publish/` 和用户上传目录已加入 `.gitignore`。

### IIS 要点

1. 安装 .NET 10 Hosting Bundle，并确认 ASP.NET Core Module 可用。
2. 将网站根目录指向 `publish` 目录。
3. Application Pool 选择 **No Managed Code**。
4. 为应用目录和上传目录授予最小必要的读写权限。
5. 配置 HTTPS、域名和环境变量；不要把密钥写入站点文件。
6. 发布前保留备份，发布失败按回滚计划恢复上一版本。

## 交付材料

- GitHub 仓库链接和最终 commit ID
- 本 README
- 测试报告（至少 12 个场景）
- 至少 2 个问题的原因、调试证据和解决方案
- Release 发布目录或可访问的部署地址
- 5–7 张幻灯片和 5–7 分钟演示

## 控制题答案

1. Ә：`dotnet publish -c Release`
2. Ә：ExceptionHandler + 日志
3. А：ASP.NET Core Module
4. Ә：Breakpoint
5. Ә：不得放在 Git 仓库的 `appsettings.json`
6. А：No Managed Code
7. А：备份和迁移计划
8. А：`ILogger<T>`
9. Ә：在干净环境执行 smoke test
10. Ә：Rollback 计划
