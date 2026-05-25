using TCSOnlineExamPortal.Models;
using TCSOnlineExamPortal.ViewModels.Exam;

namespace TCSOnlineExamPortal.Services.Interfaces;

public interface IExamService
{
    Task<List<ExamCardViewModel>> GetAvailableExamsAsync(string studentId);
    Task<ExamInstructionsViewModel?> GetInstructionsAsync(int examId);
    Task<(bool Success, string? Error, int AttemptId)> StartAttemptAsync(int examId, string studentId);
    Task<ExamAttemptViewModel?> GetAttemptAsync(int attemptId, string studentId);
    Task<(bool Success, string? Error)> SaveAnswerAsync(SaveAnswerRequest request, string studentId);
    Task<(bool Success, string? Error, bool ShouldAutoSubmit)> LogActivityAsync(LogActivityRequest request, string studentId);
    Task<(bool Success, string? Error, int AttemptId)> SubmitAsync(int attemptId, string studentId, bool autoSubmitted);
    Task<ResultViewModel?> GetResultAsync(int attemptId, string studentId);
    Task<List<StudentExamAttempt>> GetAttemptHistoryAsync(string studentId);
}
