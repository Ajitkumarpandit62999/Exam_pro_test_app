using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Models.Identity;
using TCSOnlineExamPortal.Services.Interfaces;
using TCSOnlineExamPortal.ViewModels.Analytics;

namespace TCSOnlineExamPortal.Controllers;

[Authorize(Roles = IdentitySeedData.StudentRole)]
public class StudentController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IExamService _examService;
    private readonly ApplicationDbContext _db;

    public StudentController(UserManager<ApplicationUser> userManager, IExamService examService, ApplicationDbContext db)
    {
        _userManager = userManager;
        _examService = examService;
        _db = db;
    }

    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        ViewBag.Exams = await _examService.GetAvailableExamsAsync(user!.Id);
        ViewBag.History = await _examService.GetAttemptHistoryAsync(user.Id);
        ViewBag.WeeklyPerformance = await GetWeeklyPerformanceAsync(user.Id);
        return View(user);
    }

    public async Task<IActionResult> Exams()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(await _examService.GetAvailableExamsAsync(user!.Id));
    }

    public async Task<IActionResult> History()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(await _examService.GetAttemptHistoryAsync(user!.Id));
    }

    private async Task<List<WeeklyPerformancePoint>> GetWeeklyPerformanceAsync(string studentId)
    {
        var startDate = DateTime.UtcNow.Date.AddDays(-6);
        var examRows = await _db.StudentExamAttempts
            .Where(x => x.StudentId == studentId && x.IsSubmitted && x.EndTime != null && x.EndTime >= startDate)
            .Select(x => new { x.EndTime, x.Percentage })
            .ToListAsync();

        var practiceRows = await _db.PracticeAttempts
            .Where(x => x.StudentId == studentId && x.EndTime != null && x.EndTime >= startDate && x.TotalQuestions > 0)
            .Select(x => new { x.EndTime, x.Score, x.TotalQuestions })
            .ToListAsync();

        var allAttempts = examRows
            .Select(x => new { Date = x.EndTime!.Value.Date, x.Percentage })
            .Concat(practiceRows.Select(x => new
            {
                Date = x.EndTime!.Value.Date,
                Percentage = Math.Round(x.Score / x.TotalQuestions * 100, 2)
            }))
            .ToList();
        return Enumerable.Range(0, 7)
            .Select(offset => startDate.AddDays(offset))
            .Select(date =>
            {
                var dayAttempts = allAttempts.Where(x => x.Date == date).ToList();
                return new WeeklyPerformancePoint
                {
                    Label = date.ToString("ddd"),
                    AttemptCount = dayAttempts.Count,
                    AveragePercentage = dayAttempts.Count == 0 ? 0 : Math.Round(dayAttempts.Average(x => x.Percentage), 1)
                };
            })
            .ToList();
    }
}
