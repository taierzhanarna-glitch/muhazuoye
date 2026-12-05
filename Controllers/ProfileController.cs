using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using 作业7.Data;
using 作业7.Models;

namespace 作业7.Controllers;

[Authorize]
public class ProfileController(AppDbContext db, IWebHostEnvironment environment, ILogger<ProfileController> logger) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private const long MaxAvatarSize = 2 * 1024 * 1024;

    public async Task<IActionResult> Index()
    {
        var student = await CurrentStudentAsync();
        return student is null ? NotFound("当前账号还没有学生资料。") : View(student);
    }

    public async Task<IActionResult> Edit()
    {
        var student = await CurrentStudentAsync();
        return student is null ? NotFound() : View(ToForm(student));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(StudentFormViewModel model)
    {
        var student = await CurrentStudentAsync();
        if (student is null) return NotFound();
        if (model.Avatar is not null)
        {
            var ext = Path.GetExtension(model.Avatar.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext)) ModelState.AddModelError(nameof(model.Avatar), "只允许上传 JPG、JPEG 或 PNG 图片。");
            if (model.Avatar.Length > MaxAvatarSize) ModelState.AddModelError(nameof(model.Avatar), "图片大小不能超过 2 MB。");
        }
        if (!ModelState.IsValid) { model.Id = student.Id; model.ExistingAvatarPath = student.AvatarPath; return View(model); }
        student.FullName = model.FullName.Trim(); student.Major = model.Major.Trim(); student.Email = model.Email.Trim().ToLowerInvariant(); student.Phone = model.Phone?.Trim(); student.Bio = model.Bio?.Trim();
        if (model.Avatar is not null && model.Avatar.Length > 0)
        {
            var folder = Path.Combine(environment.WebRootPath, "uploads"); Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(model.Avatar.FileName).ToLowerInvariant()}";
            await using var stream = System.IO.File.Create(Path.Combine(folder, fileName)); await model.Avatar.CopyToAsync(stream);
            DeleteAvatar(student.AvatarPath); student.AvatarPath = $"/uploads/{fileName}";
            if (student.User is not null) student.User.AvatarPath = student.AvatarPath;
        }
        await db.SaveChangesAsync();
        TempData["Success"] = "个人资料已更新。";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Student?> CurrentStudentAsync()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(id, out var userId)) return null;
        return await db.Students.Include(x => x.User).SingleOrDefaultAsync(x => x.UserId == userId);
    }

    private void DeleteAvatar(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try { var file = Path.Combine(environment.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)); if (System.IO.File.Exists(file)) System.IO.File.Delete(file); }
        catch (Exception ex) { logger.LogWarning(ex, "删除个人头像失败: {Path}", path); }
    }

    private static StudentFormViewModel ToForm(Student x) => new() { Id = x.Id, FullName = x.FullName, Email = x.Email, Major = x.Major, StudentNumber = x.StudentNumber, Phone = x.Phone, Bio = x.Bio, ExistingAvatarPath = x.AvatarPath };
}
