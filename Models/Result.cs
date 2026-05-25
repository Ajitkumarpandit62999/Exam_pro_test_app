using TCSOnlineExamPortal.Models.Enums;

namespace TCSOnlineExamPortal.Models;

public class Result
{
    public int ResultId { get; set; }
    public int AttemptId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public int ExamId { get; set; }
    public decimal Score { get; set; }
    public decimal Percentage { get; set; }
    public ResultStatus ResultStatus { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public StudentExamAttempt? Attempt { get; set; }
}
