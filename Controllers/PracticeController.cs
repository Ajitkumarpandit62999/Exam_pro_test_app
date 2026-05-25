using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.Models.Identity;
using TCSOnlineExamPortal.Services.Interfaces;

namespace TCSOnlineExamPortal.Controllers;

[Authorize(Roles = IdentitySeedData.StudentRole)]
public class PracticeController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IPracticeService _practiceService;

    public PracticeController(UserManager<ApplicationUser> userManager, IPracticeService practiceService)
    {
        _userManager = userManager;
        _practiceService = practiceService;
    }

    public async Task<IActionResult> Select() => View(await _practiceService.GetSelectionAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start()
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _practiceService.StartAdaptiveAsync(user!.Id);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Select));
        }

        TempData["Message"] = $"Adaptive practice started at {result.Difficulty} level.";
        return RedirectToAction(nameof(Attempt), new { id = result.PracticeAttemptId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> StartCustom(int? subjectId, DifficultyLevel? difficulty)
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _practiceService.StartCustomAsync(user!.Id, subjectId, difficulty);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Select));
        }

        TempData["Message"] = $"Practice started at {result.Difficulty} level.";
        return RedirectToAction(nameof(Attempt), new { id = result.PracticeAttemptId });
    }

    public async Task<IActionResult> Attempt(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var model = await _practiceService.GetAttemptAsync(id, user!.Id);
        return model is null ? RedirectToAction(nameof(History)) : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int practiceAttemptId, Dictionary<int, string?> answers)
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _practiceService.SubmitAsync(practiceAttemptId, user!.Id, answers);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Select));
        }

        return RedirectToAction(nameof(Result), new { id = practiceAttemptId });
    }

    public async Task<IActionResult> Result(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var model = await _practiceService.GetResultAsync(id, user!.Id);
        return model is null ? NotFound() : View(model);
    }

    public async Task<IActionResult> History()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(await _practiceService.GetHistoryAsync(user!.Id));
    }
}
