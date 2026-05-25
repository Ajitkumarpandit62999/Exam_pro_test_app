using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.ViewModels.Practice;

namespace TCSOnlineExamPortal.Services.Interfaces;

public interface IPracticeService
{
    Task<PracticeSelectionViewModel> GetSelectionAsync();
    Task<(bool Success, string? Error, int PracticeAttemptId, DifficultyLevel Difficulty)> StartAdaptiveAsync(string studentId);
    Task<(bool Success, string? Error, int PracticeAttemptId, DifficultyLevel Difficulty)> StartCustomAsync(string studentId, int? subjectId, DifficultyLevel? difficulty);
    Task<PracticeAttemptViewModel?> GetAttemptAsync(int practiceAttemptId, string studentId);
    Task<(bool Success, string? Error)> SubmitAsync(int practiceAttemptId, string studentId, Dictionary<int, string?> answers);
    Task<PracticeAttempt?> GetResultAsync(int practiceAttemptId, string studentId);
    Task<List<PracticeAttempt>> GetHistoryAsync(string studentId);
}
