using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Models.Identity;
using TCSOnlineExamPortal.Services.Interfaces;
using TCSOnlineExamPortal.ViewModels.Exam;

namespace TCSOnlineExamPortal.Controllers;

[Authorize(Roles = IdentitySeedData.StudentRole)]
public class ExamController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IExamService _examService;

    public ExamController(UserManager<ApplicationUser> userManager, IExamService examService)
    {
        _userManager = userManager;
        _examService = examService;
    }

    [HttpGet]
    public async Task<IActionResult> Instructions(int id)
    {
        var model = await _examService.GetInstructionsAsync(id);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(int examId, bool acceptPolicy)
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _examService.StartAttemptAsync(examId, user!.Id);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Exams", "Student");
        }

        return RedirectToAction(nameof(Attempt), new { id = result.AttemptId });
    }

    [HttpGet]
    public async Task<IActionResult> Attempt(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var model = await _examService.GetAttemptAsync(id, user!.Id);
        return model is null ? RedirectToAction("History", "Student") : View(model);
    }

    [HttpPost]
    public async Task<IActionResult> SaveAnswer([FromBody] SaveAnswerRequest request)
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _examService.SaveAnswerAsync(request, user!.Id);
        return Json(new { result.Success, result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> LogActivity([FromBody] LogActivityRequest request)
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _examService.LogActivityAsync(request, user!.Id);
        return Json(new { result.Success, result.Error, result.ShouldAutoSubmit });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int attemptId)
    {
        var user = await _userManager.GetUserAsync(User);
        var result = await _examService.SubmitAsync(attemptId, user!.Id, false);
        if (!result.Success)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Dashboard", "Student");
        }

        return RedirectToAction(nameof(Result), new { id = result.AttemptId });
    }

    [HttpGet]
    public async Task<IActionResult> Result(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        var model = await _examService.GetResultAsync(id, user!.Id);
        return model is null ? NotFound() : View(model);
    }
}
