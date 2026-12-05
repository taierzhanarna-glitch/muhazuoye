using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using 作业7.Data;
using 作业7.Models;

namespace 作业7.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _db;

        public HomeController(ILogger<HomeController> logger, AppDbContext db)
        {
            _logger = logger;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var model = BuildCapstoneModel();
            model.StudentCount = await _db.Students.CountAsync();
            model.UserCount = await _db.Users.CountAsync();
            model.AdminCount = await _db.Users.CountAsync(x => x.Role == Roles.Admin);
            model.RecentStudents = await _db.Students.AsNoTracking().OrderByDescending(x => x.Id).Take(5).ToListAsync();
            return View(model);
        }

        public IActionResult Tests() => RedirectToAction("Index", "Tests");

        public IActionResult Guide()
        {
            return View();
        }

        public IActionResult Demo()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            _logger.LogError("发生未处理异常，RequestId: {RequestId}", HttpContext.TraceIdentifier);
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        private static CapstoneViewModel BuildCapstoneModel() => new()
        {
            Checklist =
            [
                new("功能测试", "覆盖注册、登录、角色权限、CRUD、搜索、分页和文件上传", "进行中", "✓"),
                new("错误修复", "记录问题、根因、调试证据和修复方案", "已记录", "⚙"),
                new("Production 安全", "异常处理、HSTS、HTTPS 重定向和敏感配置隔离", "已配置", "🔒"),
                new("Release 发布", "通过 dotnet publish 生成可运行的 Release 包", "待发布", "↗")
            ],
            Tests =
            [
                new("T01", "使用正确数据注册", "创建用户并显示成功反馈", "待执行"),
                new("T02", "使用错误密码登录", "拒绝登录且不暴露敏感信息", "待执行"),
                new("T03", "Student 访问 Admin 操作", "返回拒绝访问页面", "待执行"),
                new("T04", "添加并编辑学生记录", "变更保存到数据库", "待执行"),
                new("T05", "按姓名和专业搜索", "显示匹配记录", "待执行"),
                new("T06", "携带搜索条件翻页", "筛选条件保持不变", "待执行"),
                new("T07", "上传 JPEG 或 PNG", "图片通过校验并显示在个人资料", "待执行"),
                new("T08", "上传不允许的文件", "文件被拒绝并显示原因", "待执行"),
                new("T09", "Production 环境触发错误", "不向用户显示 Stack Trace", "待执行"),
                new("T10", "干净环境启动 Release 包", "首页和数据库可访问", "待执行"),
                new("T11", "未登录访问受保护页面", "重定向到登录页", "待执行"),
                new("T12", "提交空表单或非法数据", "显示字段验证提示且不保存", "待执行")
            ],
            FixedIssues =
            [
                new("默认页面未体现交付状态", "项目仍是模板 Welcome 页面，无法展示第七周验收范围。", "增加仪表盘、测试报告、发布指南和演示计划页面。"),
                new("生产错误处理缺少可审计记录", "异常页面虽然已配置，但控制器没有记录 RequestId 和异常事件。", "在 Error 操作中注入 ILogger，记录请求标识，同时只向用户显示简短信息。")
            ]
        };
    }
}
