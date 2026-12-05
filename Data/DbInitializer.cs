using Microsoft.EntityFrameworkCore;
using 作业7.Models;
using 作业7.Services;

namespace 作业7.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TABLE IF NOT EXISTS TestCases (
                Id INTEGER NOT NULL CONSTRAINT PK_TestCases PRIMARY KEY AUTOINCREMENT,
                Code TEXT NOT NULL,
                Title TEXT NOT NULL,
                Steps TEXT NOT NULL,
                ExpectedResult TEXT NOT NULL,
                Status TEXT NOT NULL,
                ActualResult TEXT NULL,
                Notes TEXT NULL,
                ExecutedBy TEXT NULL,
                ExecutedAt TEXT NULL
            );
            """);
        if (await db.Users.AnyAsync())
        {
            if (!await db.TestCases.AnyAsync())
            {
                db.TestCases.AddRange(TestCases());
                await db.SaveChangesAsync();
            }
            return;
        }

        var passwords = services.GetRequiredService<PasswordService>();
        var admin = new AppUser
        {
            Name = "系统管理员",
            Email = "admin@example.com",
            Role = Roles.Admin,
            PasswordHash = passwords.Hash("Admin123!")
        };
        var studentUser = new AppUser
        {
            Name = "演示学生",
            Email = "student@example.com",
            Role = Roles.Student,
            PasswordHash = passwords.Hash("Student123!")
        };
        db.Users.AddRange(admin, studentUser);
        await db.SaveChangesAsync();

        db.Students.Add(new Student
        {
            UserId = studentUser.Id,
            FullName = studentUser.Name,
            Email = studentUser.Email,
            Major = "计算机科学与技术",
            StudentNumber = "S2026001",
            Phone = "13800000000",
            Bio = "这是演示用学生资料。"
        });
        db.Students.AddRange(
            new Student { FullName = "张小明", Email = "zhang@example.com", Major = "软件工程", StudentNumber = "S2026002", Phone = "13900000001" },
            new Student { FullName = "李小华", Email = "li@example.com", Major = "数据科学", StudentNumber = "S2026003", Phone = "13900000002" });
        db.TestCases.AddRange(TestCases());
        await db.SaveChangesAsync();
    }

    private static IEnumerable<TestCase> TestCases() =>
    [
        new() { Code = "T01", Title = "正确数据注册", Steps = "打开注册页面\n填写姓名、邮箱和有效密码\n提交注册表单", ExpectedResult = "创建用户成功" },
        new() { Code = "T02", Title = "错误密码登录", Steps = "打开登录页面\n输入已注册邮箱和错误密码\n提交登录表单", ExpectedResult = "登录失败" },
        new() { Code = "T03", Title = "Student 访问 Admin", Steps = "使用 Student 账号登录\n访问学生管理页面", ExpectedResult = "拒绝访问" },
        new() { Code = "T04", Title = "添加和编辑学生", Steps = "使用 Admin 登录\n添加一条学生记录\n编辑学生专业或电话并保存", ExpectedResult = "数据库保存成功" },
        new() { Code = "T05", Title = "按姓名和专业搜索", Steps = "打开学生列表\n输入学生姓名或专业\n提交搜索", ExpectedResult = "显示匹配记录" },
        new() { Code = "T06", Title = "搜索条件下分页", Steps = "输入搜索条件\n进入下一页", ExpectedResult = "保留搜索条件" },
        new() { Code = "T07", Title = "上传 JPEG 或 PNG", Steps = "打开个人资料编辑\n选择 JPG、JPEG 或 PNG 图片\n保存", ExpectedResult = "上传成功并显示头像" },
        new() { Code = "T08", Title = "上传不允许的文件", Steps = "选择非图片文件\n提交上传", ExpectedResult = "拒绝上传并显示验证提示" },
        new() { Code = "T09", Title = "Production 环境错误处理", Steps = "使用 Production 启动\n触发一个受控错误\n查看错误页面", ExpectedResult = "不显示 Stack Trace" },
        new() { Code = "T10", Title = "Release 版本启动", Steps = "执行 dotnet publish\n在干净环境启动发布目录\n打开网站首页", ExpectedResult = "网站正常运行" },
        new() { Code = "T11", Title = "删除学生记录", Steps = "使用 Admin 登录\n打开学生列表\n删除一条学生记录并确认", ExpectedResult = "删除成功" },
        new() { Code = "T12", Title = "提交空表单或非法数据", Steps = "打开添加学生页面\n不填写必填字段或输入非法邮箱\n提交表单", ExpectedResult = "显示验证提示" }
    ];
}
