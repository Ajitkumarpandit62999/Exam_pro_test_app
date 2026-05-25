using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.Models.Identity;
using TCSOnlineExamPortal.ViewModels.Admin;
using TCSOnlineExamPortal.ViewModels.Analytics;

namespace TCSOnlineExamPortal.Controllers;

[Authorize(Roles = IdentitySeedData.AdminRole)]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    public async Task<IActionResult> Dashboard()
    {
        var students = await _userManager.GetUsersInRoleAsync(IdentitySeedData.StudentRole);
        return View(new DashboardViewModel
        {
            SubjectCount = await _db.Subjects.CountAsync(),
            QuestionCount = await _db.Questions.CountAsync(),
            ActiveExamCount = await _db.Exams.CountAsync(x => x.IsActive),
            StudentCount = students.Count,
            AttemptCount = await _db.StudentExamAttempts.CountAsync(),
            CheatingLogCount = await _db.CheatingLogs.CountAsync(),
            WeeklyPerformance = await GetWeeklyPerformanceAsync(),
            ScoreDistribution = await GetScoreDistributionAsync()
        });
    }

    public async Task<IActionResult> Subjects() => View(await _db.Subjects.OrderBy(x => x.SubjectName).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> SubjectForm(int? id) =>
        View(id is null ? new Subject() : await _db.Subjects.FindAsync(id) ?? new Subject());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SubjectForm(Subject subject)
    {
        if (!ModelState.IsValid) return View(subject);
        if (subject.SubjectId == 0) _db.Subjects.Add(subject); else _db.Subjects.Update(subject);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Subjects));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSubject(int id)
    {
        var subject = await _db.Subjects.FindAsync(id);
        if (subject is not null)
        {
            _db.Subjects.Remove(subject);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Subjects));
    }

    public async Task<IActionResult> Exams() => View(await _db.Exams.Include(x => x.Subject).OrderByDescending(x => x.CreatedDate).ToListAsync());

    [HttpGet]
    public async Task<IActionResult> ExamForm(int? id)
    {
        await LoadSubjects();
        return View(id is null ? new Exam { DurationInMinutes = 60, AllowedTabSwitchCount = 3 } : await _db.Exams.FindAsync(id) ?? new Exam());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ExamForm(Exam exam)
    {
        if (!ModelState.IsValid)
        {
            await LoadSubjects();
            return View(exam);
        }
        if (exam.ExamId == 0) _db.Exams.Add(exam); else _db.Exams.Update(exam);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Exams));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteExam(int id)
    {
        var exam = await _db.Exams.FindAsync(id);
        if (exam is not null)
        {
            _db.Exams.Remove(exam);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Exams));
    }

    public async Task<IActionResult> Questions(int? examId, DifficultyLevel? difficulty)
    {
        await LoadQuestionLists();
        ViewBag.SelectedExamId = examId;
        ViewBag.SelectedDifficulty = difficulty;
        var query = _db.Questions.Include(x => x.Exam).Include(x => x.Subject).AsQueryable();
        if (examId is not null) query = query.Where(x => x.ExamId == examId);
        if (difficulty is not null) query = query.Where(x => x.DifficultyLevel == difficulty);
        return View(await query.OrderByDescending(x => x.CreatedDate).ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> QuestionForm(int? id, bool isPracticeQuestion = false)
    {
        await LoadQuestionLists();
        return View(id is null ? new Question { Marks = 1, IsPracticeQuestion = isPracticeQuestion } : await _db.Questions.FindAsync(id) ?? new Question());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> QuestionForm(Question question)
    {
        question.IsScenarioBased = question.DifficultyLevel == DifficultyLevel.ScenarioBased || !string.IsNullOrWhiteSpace(question.ScenarioText);
        if (!ModelState.IsValid)
        {
            await LoadQuestionLists();
            return View(question);
        }
        if (question.QuestionId == 0) _db.Questions.Add(question); else _db.Questions.Update(question);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Questions));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        var question = await _db.Questions.FindAsync(id);
        if (question is not null)
        {
            _db.Questions.Remove(question);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Questions));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BulkUploadQuestions(IFormFile file, int subjectId, int? examId, bool isPracticeQuestion)
    {
        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Upload a CSV file.";
            return RedirectToAction(nameof(Questions));
        }

        using var reader = new StreamReader(file.OpenReadStream());
        _ = await reader.ReadLineAsync();
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            var values = line.Split(',');
            if (values.Length < 9) continue;
            _db.Questions.Add(new Question
            {
                SubjectId = subjectId,
                ExamId = isPracticeQuestion ? null : examId,
                QuestionText = values[0],
                OptionA = values[1],
                OptionB = values[2],
                OptionC = values[3],
                OptionD = values[4],
                CorrectOption = values[5].Trim().ToUpperInvariant(),
                Explanation = values[6],
                DifficultyLevel = Enum.TryParse<DifficultyLevel>(values[7], true, out var d) ? d : DifficultyLevel.Easy,
                Marks = decimal.TryParse(values[8], out var m) ? m : 1,
                IsPracticeQuestion = isPracticeQuestion
            });
        }
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Questions));
    }

    public async Task<IActionResult> Students() => View(await _userManager.GetUsersInRoleAsync(IdentitySeedData.StudentRole));

    public async Task<IActionResult> Attempts() => View(await _db.StudentExamAttempts.Include(x => x.Student).Include(x => x.Exam).OrderByDescending(x => x.StartTime).ToListAsync());

    public async Task<IActionResult> Results() => View(await _db.StudentExamAttempts.Include(x => x.Student).Include(x => x.Exam).Where(x => x.IsSubmitted).OrderByDescending(x => x.EndTime).ToListAsync());

    public async Task<IActionResult> CheatingLogs() => View(await _db.CheatingLogs.Include(x => x.Student).OrderByDescending(x => x.CreatedDateTime).ToListAsync());

    public async Task<IActionResult> ExportResultsCsv()
    {
        var rows = await _db.StudentExamAttempts.Include(x => x.Student).Include(x => x.Exam).Where(x => x.IsSubmitted).ToListAsync();
        var csv = new StringBuilder("Student,Email,Exam,Score,Percentage,Status,TabSwitches,FullscreenExits\r\n");
        foreach (var row in rows)
        {
            csv.AppendLine($"\"{row.Student?.FullName}\",\"{row.Student?.Email}\",\"{row.Exam?.ExamTitle}\",{row.Score},{row.Percentage},{row.ResultStatus},{row.TabSwitchCount},{row.FullscreenExitCount}");
        }
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "exam-results.csv");
    }

    public async Task<IActionResult> ExportResultsPdf()
    {
        var rows = await _db.StudentExamAttempts.Include(x => x.Student).Include(x => x.Exam).Where(x => x.IsSubmitted).ToListAsync();
        return File(BuildSimplePdf(rows), "application/pdf", "exam-results.pdf");
    }

    private async Task LoadSubjects()
    {
        ViewBag.Subjects = new SelectList(await _db.Subjects.OrderBy(x => x.SubjectName).ToListAsync(), "SubjectId", "SubjectName");
    }

    private async Task LoadQuestionLists()
    {
        ViewBag.Subjects = new SelectList(await _db.Subjects.OrderBy(x => x.SubjectName).ToListAsync(), "SubjectId", "SubjectName");
        ViewBag.Exams = new SelectList(await _db.Exams.OrderBy(x => x.ExamTitle).ToListAsync(), "ExamId", "ExamTitle");
    }

    private async Task<List<WeeklyPerformancePoint>> GetWeeklyPerformanceAsync()
    {
        var startDate = DateTime.UtcNow.Date.AddDays(-6);
        var rows = await _db.StudentExamAttempts
            .Where(x => x.IsSubmitted && x.EndTime != null && x.EndTime >= startDate)
            .Select(x => new { x.EndTime, x.Percentage })
            .ToListAsync();

        return Enumerable.Range(0, 7)
            .Select(offset => startDate.AddDays(offset))
            .Select(date =>
            {
                var attempts = rows.Where(x => x.EndTime!.Value.Date == date).ToList();
                return new WeeklyPerformancePoint
                {
                    Label = date.ToString("ddd"),
                    AttemptCount = attempts.Count,
                    AveragePercentage = attempts.Count == 0 ? 0 : Math.Round(attempts.Average(x => x.Percentage), 1)
                };
            })
            .ToList();
    }

    private async Task<List<ScoreDistributionPoint>> GetScoreDistributionAsync()
    {
        var startDate = DateTime.UtcNow.Date.AddDays(-6);
        var rows = await _db.StudentExamAttempts
            .Where(x => x.IsSubmitted && x.EndTime != null && x.EndTime >= startDate)
            .Select(x => new { x.StudentId, x.EndTime, x.Percentage })
            .ToListAsync();

        var latestStudentScores = rows
            .GroupBy(x => x.StudentId)
            .Select(x => x.OrderByDescending(row => row.EndTime).First().Percentage)
            .ToList();

        return new List<ScoreDistributionPoint>
        {
            new() { Label = "0-39%", StudentCount = latestStudentScores.Count(x => x < 40) },
            new() { Label = "40-59%", StudentCount = latestStudentScores.Count(x => x >= 40 && x < 60) },
            new() { Label = "60-79%", StudentCount = latestStudentScores.Count(x => x >= 60 && x < 80) },
            new() { Label = "80-100%", StudentCount = latestStudentScores.Count(x => x >= 80) }
        };
    }

    private static byte[] BuildSimplePdf(List<StudentExamAttempt> rows)
    {
        var lines = new List<string> { "Exam Results Report", $"Generated: {DateTime.UtcNow:u}", string.Empty };
        lines.AddRange(rows.Select(row => $"{row.Student?.FullName} | {row.Exam?.ExamTitle} | Score {row.Score} | {row.Percentage}% | {row.ResultStatus}"));

        static string Escape(string text) => text.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");

        var content = new StringBuilder("BT /F1 11 Tf 50 780 Td 14 TL ");
        foreach (var line in lines.Take(45))
        {
            content.Append('(').Append(Escape(line)).Append(") Tj T* ");
        }
        content.Append("ET");

        var objects = new List<string>
        {
            "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj\n",
            "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj\n",
            "3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 612 792] /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >> endobj\n",
            "4 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj\n",
            $"5 0 obj << /Length {Encoding.ASCII.GetByteCount(content.ToString())} >> stream\n{content}\nendstream endobj\n"
        };

        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int> { 0 };
        foreach (var obj in objects)
        {
            offsets.Add(Encoding.ASCII.GetByteCount(pdf.ToString()));
            pdf.Append(obj);
        }

        var xref = Encoding.ASCII.GetByteCount(pdf.ToString());
        pdf.Append("xref\n0 6\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1))
        {
            pdf.Append(offset.ToString("D10")).Append(" 00000 n \n");
        }
        pdf.Append("trailer << /Root 1 0 R /Size 6 >>\nstartxref\n").Append(xref).Append("\n%%EOF");
        return Encoding.ASCII.GetBytes(pdf.ToString());
    }
}
