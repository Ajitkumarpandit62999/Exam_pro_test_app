namespace TCSOnlineExamPortal.ViewModels.Exam;

public class ExamInstructionsViewModel
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int DurationInMinutes { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal PassingMarks { get; set; }
    public int AllowedTabSwitchCount { get; set; }
    public bool NegativeMarkingEnabled { get; set; }
}
