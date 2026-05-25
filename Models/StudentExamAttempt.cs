using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.Models.Identity;

namespace TCSOnlineExamPortal.Models;

public class StudentExamAttempt
{
    public int AttemptId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    public bool IsSubmitted { get; set; }
    public bool IsAutoSubmitted { get; set; }
    public int TabSwitchCount { get; set; }
    public int FullscreenExitCount { get; set; }
    public decimal Score { get; set; }
    public decimal Percentage { get; set; }
    public ResultStatus ResultStatus { get; set; } = ResultStatus.Pending;

    public ApplicationUser? Student { get; set; }
    public Exam? Exam { get; set; }
    public Result? Result { get; set; }
    public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    public ICollection<CheatingLog> CheatingLogs { get; set; } = new List<CheatingLog>();
}
