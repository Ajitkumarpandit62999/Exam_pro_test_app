using Microsoft.EntityFrameworkCore;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.Services.Interfaces;
using TCSOnlineExamPortal.ViewModels.Exam;

namespace TCSOnlineExamPortal.Services;

public class ExamService : IExamService
{
    private readonly ApplicationDbContext _db;

    public ExamService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<ExamCardViewModel>> GetAvailableExamsAsync(string studentId)
    {
        var attempts = await _db.StudentExamAttempts
            .Where(x => x.StudentId == studentId)
            .Select(x => x.ExamId)
            .ToListAsync();

        return await _db.Exams
            .Include(x => x.Subject)
            .Where(x => x.IsActive)
            .OrderByDescending(x => x.CreatedDate)
            .Select(x => new ExamCardViewModel
            {
                ExamId = x.ExamId,
                ExamTitle = x.ExamTitle,
                SubjectName = x.Subject == null ? string.Empty : x.Subject.SubjectName,
                Description = x.Description,
                DurationInMinutes = x.DurationInMinutes,
                TotalMarks = x.TotalMarks,
                PassingMarks = x.PassingMarks,
                AlreadyAttempted = attempts.Contains(x.ExamId),
                CanAttempt = x.AllowMultipleAttempts || !attempts.Contains(x.ExamId)
            })
            .ToListAsync();
    }

    public async Task<ExamInstructionsViewModel?> GetInstructionsAsync(int examId)
    {
        return await _db.Exams.Where(x => x.ExamId == examId && x.IsActive)
            .Select(x => new ExamInstructionsViewModel
            {
                ExamId = x.ExamId,
                ExamTitle = x.ExamTitle,
                DurationInMinutes = x.DurationInMinutes,
                TotalMarks = x.TotalMarks,
                PassingMarks = x.PassingMarks,
                AllowedTabSwitchCount = x.AllowedTabSwitchCount,
                NegativeMarkingEnabled = x.NegativeMarkingEnabled
            }).FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string? Error, int AttemptId)> StartAttemptAsync(int examId, string studentId)
    {
        var exam = await _db.Exams.Include(x => x.Questions)
            .FirstOrDefaultAsync(x => x.ExamId == examId && x.IsActive);
        if (exam is null)
        {
            return (false, "Exam is not available.", 0);
        }

        if (!exam.Questions.Any(q => !q.IsPracticeQuestion))
        {
            return (false, "No questions are configured for this exam.", 0);
        }

        var attempted = await _db.StudentExamAttempts.AnyAsync(x => x.ExamId == examId && x.StudentId == studentId);
        if (attempted && !exam.AllowMultipleAttempts)
        {
            return (false, "Multiple attempts are not allowed for this exam.", 0);
        }

        var attempt = new StudentExamAttempt
        {
            ExamId = examId,
            StudentId = studentId,
            StartTime = DateTime.UtcNow
        };
        _db.StudentExamAttempts.Add(attempt);
        await _db.SaveChangesAsync();
        return (true, null, attempt.AttemptId);
    }

    public async Task<ExamAttemptViewModel?> GetAttemptAsync(int attemptId, string studentId)
    {
        var attempt = await _db.StudentExamAttempts.Include(x => x.Exam)
            .FirstOrDefaultAsync(x => x.AttemptId == attemptId && x.StudentId == studentId);
        if (attempt?.Exam is null || attempt.IsSubmitted)
        {
            return null;
        }

        if (IsExpired(attempt))
        {
            await SubmitAsync(attemptId, studentId, true);
            return null;
        }

        var answers = await _db.StudentAnswers.Where(x => x.AttemptId == attemptId).ToListAsync();
        var questions = await _db.Questions
            .Where(x => x.ExamId == attempt.ExamId && !x.IsPracticeQuestion)
            .OrderBy(x => x.QuestionId)
            .ToListAsync();

        return new ExamAttemptViewModel
        {
            AttemptId = attempt.AttemptId,
            ExamId = attempt.ExamId,
            ExamTitle = attempt.Exam.ExamTitle,
            RemainingSeconds = GetRemainingSeconds(attempt),
            AllowedTabSwitchCount = attempt.Exam.AllowedTabSwitchCount,
            TabSwitchCount = attempt.TabSwitchCount,
            FullscreenExitCount = attempt.FullscreenExitCount,
            Questions = questions.Select((q, index) =>
            {
                var answer = answers.FirstOrDefault(a => a.QuestionId == q.QuestionId);
                return new AttemptQuestionViewModel
                {
                    QuestionId = q.QuestionId,
                    Number = index + 1,
                    QuestionText = q.QuestionText,
                    ScenarioText = q.ScenarioText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    SelectedOption = answer?.SelectedOption,
                    IsMarkedForReview = answer?.IsMarkedForReview ?? false
                };
            }).ToList()
        };
    }

    public async Task<(bool Success, string? Error)> SaveAnswerAsync(SaveAnswerRequest request, string studentId)
    {
        var attempt = await _db.StudentExamAttempts.Include(x => x.Exam)
            .FirstOrDefaultAsync(x => x.AttemptId == request.AttemptId && x.StudentId == studentId);
        if (attempt?.Exam is null || attempt.IsSubmitted)
        {
            return (false, "Attempt is already submitted or invalid.");
        }

        if (IsExpired(attempt))
        {
            await SubmitAsync(attempt.AttemptId, studentId, true);
            return (false, "Exam time has ended.");
        }

        if (!string.IsNullOrWhiteSpace(request.SelectedOption) && !"ABCD".Contains(request.SelectedOption))
        {
            return (false, "Invalid selected option.");
        }

        var answer = await _db.StudentAnswers
            .FirstOrDefaultAsync(x => x.AttemptId == request.AttemptId && x.QuestionId == request.QuestionId);
        if (answer is null)
        {
            answer = new StudentAnswer { AttemptId = request.AttemptId, QuestionId = request.QuestionId };
            _db.StudentAnswers.Add(answer);
        }

        answer.SelectedOption = request.SelectedOption;
        answer.IsMarkedForReview = request.IsMarkedForReview;
        answer.SavedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error, bool ShouldAutoSubmit)> LogActivityAsync(LogActivityRequest request, string studentId)
    {
        var attempt = await _db.StudentExamAttempts.Include(x => x.Exam)
            .FirstOrDefaultAsync(x => x.AttemptId == request.AttemptId && x.StudentId == studentId);
        if (attempt?.Exam is null || attempt.IsSubmitted)
        {
            return (false, "Invalid attempt.", false);
        }

        if (request.ActivityType is "TabSwitch" or "WindowBlur" or "BrowserMinimize")
        {
            attempt.TabSwitchCount++;
        }
        else if (request.ActivityType == "FullscreenExit")
        {
            attempt.FullscreenExitCount++;
        }

        _db.CheatingLogs.Add(new CheatingLog
        {
            AttemptId = attempt.AttemptId,
            StudentId = studentId,
            ExamId = attempt.ExamId,
            ActivityType = request.ActivityType,
            ActivityDescription = request.ActivityDescription,
            CreatedDateTime = DateTime.UtcNow
        });

        var shouldAutoSubmit = attempt.TabSwitchCount > attempt.Exam.AllowedTabSwitchCount || IsExpired(attempt);
        await _db.SaveChangesAsync();
        if (shouldAutoSubmit)
        {
            await SubmitAsync(attempt.AttemptId, studentId, true);
        }

        return (true, null, shouldAutoSubmit);
    }

    public async Task<(bool Success, string? Error, int AttemptId)> SubmitAsync(int attemptId, string studentId, bool autoSubmitted)
    {
        var attempt = await _db.StudentExamAttempts.Include(x => x.Exam)
            .FirstOrDefaultAsync(x => x.AttemptId == attemptId && x.StudentId == studentId);
        if (attempt?.Exam is null)
        {
            return (false, "Invalid attempt.", attemptId);
        }

        if (attempt.IsSubmitted)
        {
            return (true, null, attemptId);
        }

        var questions = await _db.Questions.Where(x => x.ExamId == attempt.ExamId && !x.IsPracticeQuestion).ToListAsync();
        var answers = await _db.StudentAnswers.Where(x => x.AttemptId == attemptId).ToListAsync();
        decimal score = 0;

        foreach (var question in questions)
        {
            var answer = answers.FirstOrDefault(x => x.QuestionId == question.QuestionId);
            if (answer is null || string.IsNullOrWhiteSpace(answer.SelectedOption))
            {
                continue;
            }

            answer.IsCorrect = answer.SelectedOption == question.CorrectOption;
            answer.MarksAwarded = answer.IsCorrect
                ? question.Marks
                : attempt.Exam.NegativeMarkingEnabled ? -question.NegativeMarks : 0;
            score += answer.MarksAwarded;
        }

        var percentage = attempt.Exam.TotalMarks <= 0 ? 0 : Math.Round(score / attempt.Exam.TotalMarks * 100, 2);
        attempt.EndTime = DateTime.UtcNow;
        attempt.IsSubmitted = true;
        attempt.IsAutoSubmitted = autoSubmitted;
        attempt.Score = score;
        attempt.Percentage = percentage;
        attempt.ResultStatus = autoSubmitted ? ResultStatus.AutoSubmitted : score >= attempt.Exam.PassingMarks ? ResultStatus.Passed : ResultStatus.Failed;

        _db.Results.Add(new Result
        {
            AttemptId = attempt.AttemptId,
            StudentId = studentId,
            ExamId = attempt.ExamId,
            Score = score,
            Percentage = percentage,
            ResultStatus = attempt.ResultStatus
        });

        await _db.SaveChangesAsync();
        return (true, null, attemptId);
    }

    public async Task<ResultViewModel?> GetResultAsync(int attemptId, string studentId)
    {
        return await _db.StudentExamAttempts.Include(x => x.Exam)
            .Where(x => x.AttemptId == attemptId && x.StudentId == studentId && x.IsSubmitted)
            .Select(x => new ResultViewModel
            {
                AttemptId = x.AttemptId,
                ExamTitle = x.Exam == null ? string.Empty : x.Exam.ExamTitle,
                Score = x.Score,
                Percentage = x.Percentage,
                ResultStatus = x.ResultStatus,
                TabSwitchCount = x.TabSwitchCount,
                FullscreenExitCount = x.FullscreenExitCount,
                IsAutoSubmitted = x.IsAutoSubmitted
            }).FirstOrDefaultAsync();
    }

    public Task<List<StudentExamAttempt>> GetAttemptHistoryAsync(string studentId)
    {
        return _db.StudentExamAttempts.Include(x => x.Exam)
            .Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.StartTime)
            .ToListAsync();
    }

    private static bool IsExpired(StudentExamAttempt attempt) =>
        DateTime.UtcNow > attempt.StartTime.AddMinutes(attempt.Exam?.DurationInMinutes ?? 0);

    private static int GetRemainingSeconds(StudentExamAttempt attempt)
    {
        var end = attempt.StartTime.AddMinutes(attempt.Exam?.DurationInMinutes ?? 0);
        return Math.Max(0, (int)(end - DateTime.UtcNow).TotalSeconds);
    }
}
