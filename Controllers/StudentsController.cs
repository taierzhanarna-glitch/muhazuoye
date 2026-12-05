using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using 作业7.Data;
using 作业7.Models;

namespace 作业7.Controllers;

[Authorize(Roles = Roles.Admin)]
public class StudentsController(AppDbContext db, IWebHostEnvironment environment, ILogger<StudentsController> logger) : Controller
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png"];
    private const long MaxAvatarSize = 2 * 1024 * 1024;

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        const int pageSize = 8;
        var query = db.Students.AsNoTracking().OrderBy(x => x.Id).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(x => x.FullName.Contains(search) || x.Major.Contains(search)).OrderBy(x => x.Id);
        }
        var total = await query.CountAsync();
        page = Math.Max(1, Math.Min(page, Math.Max(1, (int)Math.Ceiling(total / (double)pageSize))));
        var students = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.TotalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        ViewBag.Total = total;
        return View(students);
    }

    public IActionResult Create() => View(new StudentFormViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentFormViewModel model)
    {
        await ValidateAvatarAsync(model.Avatar);
        if (await db.Students.AnyAsync(x => x.StudentNumber == model.StudentNumber)) ModelState.AddModelError(nameof(model.StudentNumber), "该学号已存在。");
        if (!ModelState.IsValid) return View(model);
        var student = new Student { FullName = model.FullName.Trim(), Email = model.Email.Trim().ToLowerInvariant(), Major = model.Major.Trim(), StudentNumber = model.StudentNumber.Trim(), Phone = model.Phone?.Trim(), Bio = model.Bio?.Trim() };
        student.AvatarPath = await SaveAvatarAsync(model.Avatar);
        db.Students.Add(student);
        await db.SaveChangesAsync();
        TempData["Success"] = "学生已成功添加。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();
        return View(ToForm(student));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudentFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        await ValidateAvatarAsync(model.Avatar);
        if (await db.Students.AnyAsync(x => x.StudentNumber == model.StudentNumber && x.Id != id)) ModelState.AddModelError(nameof(model.StudentNumber), "该学号已存在。");
        if (!ModelState.IsValid) return View(model);
        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();
        student.FullName = model.FullName.Trim(); student.Email = model.Email.Trim().ToLowerInvariant(); student.Major = model.Major.Trim(); student.StudentNumber = model.StudentNumber.Trim(); student.Phone = model.Phone?.Trim(); student.Bio = model.Bio?.Trim();
        var newAvatar = await SaveAvatarAsync(model.Avatar);
        if (newAvatar is not null) { DeleteAvatar(student.AvatarPath); student.AvatarPath = newAvatar; }
        await db.SaveChangesAsync();
        TempData["Success"] = "学生资料已更新。";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var student = await db.Students.FindAsync(id);
        if (student is null) return NotFound();
        DeleteAvatar(student.AvatarPath);
        db.Students.Remove(student);
        await db.SaveChangesAsync();
        TempData["Success"] = "学生已删除。";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateAvatarAsync(IFormFile? avatar)
    {
        if (avatar is null || avatar.Length == 0) return;
        var extension = Path.GetExtension(avatar.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension)) ModelState.AddModelError("Avatar", "只允许上传 JPG、JPEG 或 PNG 图片。");
        if (avatar.Length > MaxAvatarSize) ModelState.AddModelError("Avatar", "图片大小不能超过 2 MB。");
        await Task.CompletedTask;
    }

    private async Task<string?> SaveAvatarAsync(IFormFile? avatar)
    {
        if (avatar is null || avatar.Length == 0) return null;
        var folder = Path.Combine(environment.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(avatar.FileName).ToLowerInvariant()}";
        var filePath = Path.Combine(folder, fileName);
        await using var stream = System.IO.File.Create(filePath);
        await avatar.CopyToAsync(stream);
        return $"/uploads/{fileName}";
    }

    private void DeleteAvatar(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return;
        try { var file = Path.Combine(environment.WebRootPath, path.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)); if (System.IO.File.Exists(file)) System.IO.File.Delete(file); }
        catch (Exception ex) { logger.LogWarning(ex, "删除头像文件失败: {Path}", path); }
    }

    private static StudentFormViewModel ToForm(Student x) => new() { Id = x.Id, FullName = x.FullName, Email = x.Email, Major = x.Major, StudentNumber = x.StudentNumber, Phone = x.Phone, Bio = x.Bio, ExistingAvatarPath = x.AvatarPath };
}
