using Microsoft.EntityFrameworkCore;
using TCSOnlineExamPortal.Data;
using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.Services.Interfaces;
using TCSOnlineExamPortal.ViewModels.Exam;
using TCSOnlineExamPortal.ViewModels.Practice;

namespace TCSOnlineExamPortal.Services;

public class PracticeService : IPracticeService
{
    private readonly ApplicationDbContext _db;

    public PracticeService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<PracticeSelectionViewModel> GetSelectionAsync()
    {
        var counts = await _db.Questions
            .Where(x => x.IsPracticeQuestion)
            .GroupBy(x => x.DifficultyLevel)
            .Select(x => new { Difficulty = x.Key, Count = x.Count() })
            .ToDictionaryAsync(x => x.Difficulty, x => x.Count);

        var subjects = await _db.Subjects
            .Where(x => x.IsActive && x.Questions.Any(q => q.IsPracticeQuestion))
            .Select(x => new PracticeSubjectOption
            {
                SubjectId = x.SubjectId,
                SubjectName = x.SubjectName,
                QuestionCount = x.Questions.Count(q => q.IsPracticeQuestion)
            })
            .OrderBy(x => x.SubjectName)
            .ToListAsync();

        return new PracticeSelectionViewModel { AvailableCounts = counts, Subjects = subjects };
    }

    public async Task<(bool Success, string? Error, int PracticeAttemptId, DifficultyLevel Difficulty)> StartAdaptiveAsync(string studentId)
    {
        var difficulty = await GetAdaptiveDifficultyAsync(studentId);
        var questions = await _db.Questions
            .Where(x => x.IsPracticeQuestion && x.DifficultyLevel == difficulty)
            .OrderBy(x => Guid.NewGuid())
            .Take(10)
            .ToListAsync();

        if (questions.Count == 0)
        {
            return (false, "No programming practice questions are available yet.", 0, difficulty);
        }

        var attempt = new PracticeAttempt
        {
            StudentId = studentId,
            DifficultyLevel = difficulty,
            TotalQuestions = questions.Count
        };

        foreach (var question in questions)
        {
            attempt.PracticeAnswers.Add(new PracticeAnswer { QuestionId = question.QuestionId });
        }

        _db.PracticeAttempts.Add(attempt);
        await _db.SaveChangesAsync();
        return (true, null, attempt.PracticeAttemptId, difficulty);
    }

    public async Task<(bool Success, string? Error, int PracticeAttemptId, DifficultyLevel Difficulty)> StartCustomAsync(string studentId, int? subjectId, DifficultyLevel? difficulty)
    {
        var query = _db.Questions.Where(x => x.IsPracticeQuestion);
        if (subjectId is not null)
        {
            query = query.Where(x => x.SubjectId == subjectId);
        }

        if (difficulty is not null)
        {
            query = query.Where(x => x.DifficultyLevel == difficulty);
        }

        var questions = await query
            .OrderBy(x => Guid.NewGuid())
            .Take(10)
            .ToListAsync();

        if (questions.Count == 0)
        {
            return (false, "No practice questions match your selected type.", 0, difficulty ?? DifficultyLevel.Easy);
        }

        var attemptDifficulty = difficulty ?? questions[0].DifficultyLevel;
        var attempt = new PracticeAttempt
        {
            StudentId = studentId,
            DifficultyLevel = attemptDifficulty,
            TotalQuestions = questions.Count
        };

        foreach (var question in questions)
        {
            attempt.PracticeAnswers.Add(new PracticeAnswer { QuestionId = question.QuestionId });
        }

        _db.PracticeAttempts.Add(attempt);
        await _db.SaveChangesAsync();
        return (true, null, attempt.PracticeAttemptId, attemptDifficulty);
    }

    public async Task<PracticeAttemptViewModel?> GetAttemptAsync(int practiceAttemptId, string studentId)
    {
        var attempt = await _db.PracticeAttempts
            .Include(x => x.PracticeAnswers)
            .ThenInclude(x => x.Question)
            .FirstOrDefaultAsync(x => x.PracticeAttemptId == practiceAttemptId && x.StudentId == studentId);
        if (attempt is null || attempt.EndTime is not null)
        {
            return null;
        }

        return new PracticeAttemptViewModel
        {
            PracticeAttemptId = attempt.PracticeAttemptId,
            Questions = attempt.PracticeAnswers.Where(x => x.Question is not null)
                .Select((x, i) => new AttemptQuestionViewModel
                {
                    QuestionId = x.QuestionId,
                    Number = i + 1,
                    QuestionText = x.Question!.QuestionText,
                    ScenarioText = x.Question.ScenarioText,
                    OptionA = x.Question.OptionA,
                    OptionB = x.Question.OptionB,
                    OptionC = x.Question.OptionC,
                    OptionD = x.Question.OptionD
                }).ToList()
        };
    }

    public async Task<(bool Success, string? Error)> SubmitAsync(int practiceAttemptId, string studentId, Dictionary<int, string?> answers)
    {
        var attempt = await _db.PracticeAttempts
            .Include(x => x.PracticeAnswers)
            .ThenInclude(x => x.Question)
            .FirstOrDefaultAsync(x => x.PracticeAttemptId == practiceAttemptId && x.StudentId == studentId);

        if (attempt is null || attempt.EndTime is not null)
        {
            return (false, "Invalid practice attempt.");
        }

        decimal score = 0;
        foreach (var answer in attempt.PracticeAnswers)
        {
            answers.TryGetValue(answer.QuestionId, out var selected);
            answer.SelectedOption = selected;
            answer.IsCorrect = selected == answer.Question?.CorrectOption;
            if (answer.IsCorrect)
            {
                score += answer.Question?.Marks ?? 1;
            }
        }

        attempt.Score = score;
        attempt.EndTime = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public Task<PracticeAttempt?> GetResultAsync(int practiceAttemptId, string studentId)
    {
        return _db.PracticeAttempts.Include(x => x.PracticeAnswers)
            .ThenInclude(x => x.Question)
            .FirstOrDefaultAsync(x => x.PracticeAttemptId == practiceAttemptId && x.StudentId == studentId);
    }

    public Task<List<PracticeAttempt>> GetHistoryAsync(string studentId)
    {
        return _db.PracticeAttempts.Where(x => x.StudentId == studentId)
            .OrderByDescending(x => x.StartTime)
            .ToListAsync();
    }

    private async Task<DifficultyLevel> GetAdaptiveDifficultyAsync(string studentId)
    {
        var last = await _db.PracticeAttempts
            .Where(x => x.StudentId == studentId && x.EndTime != null && x.TotalQuestions > 0)
            .OrderByDescending(x => x.EndTime)
            .FirstOrDefaultAsync();

        if (last is null)
        {
            return DifficultyLevel.Easy;
        }

        var percentage = last.Score / last.TotalQuestions * 100;
        if (percentage < 50)
        {
            return DifficultyLevel.Easy;
        }

        return percentage >= 80 ? DifficultyLevel.Hard : DifficultyLevel.Medium;
    }
}
