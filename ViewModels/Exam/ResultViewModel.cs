using TCSOnlineExamPortal.Models.Enums;

namespace TCSOnlineExamPortal.ViewModels.Exam;

public class ResultViewModel
{
    public int AttemptId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public decimal Score { get; set; }
    public decimal Percentage { get; set; }
    public ResultStatus ResultStatus { get; set; }
    public int TabSwitchCount { get; set; }
    public int FullscreenExitCount { get; set; }
    public bool IsAutoSubmitted { get; set; }
}
