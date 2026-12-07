using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using 作业7.Data;
using 作业7.Models;

namespace 作业7.Controllers;

public class TestsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var tests = await db.TestCases.AsNoTracking().OrderBy(x => x.Code).ToListAsync();
        ViewBag.Bugs = await db.BugRecords.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        return View(tests);
    }

    public async Task<IActionResult> Details(int id)
    {
        var test = await db.TestCases.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if (test is null) return NotFound();
        return View(test);
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Record(TestResultViewModel model)
    {
        var test = await db.TestCases.FindAsync(model.Id);
        if (test is null) return NotFound();
        if (!new[] { TestStatuses.Pending, TestStatuses.Passed, TestStatuses.Failed }.Contains(model.Status))
            ModelState.AddModelError(nameof(model.Status), "请选择有效的测试状态。");
        if (!ModelState.IsValid) return View("Details", test);
        test.Status = model.Status;
        test.ActualResult = model.ActualResult.Trim();
        test.Notes = model.Notes?.Trim();
        test.Evidence = model.Evidence?.Trim();
        test.ExecutedBy = User.Identity?.Name;
        test.ExecutedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        TempData["TestSuccess"] = $"{test.Code} 测试结果已登记。";
        return RedirectToAction(nameof(Details), new { id = test.Id });
    }
}
