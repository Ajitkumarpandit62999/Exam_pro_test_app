namespace TCSOnlineExamPortal.ViewModels.Exam;

public class ExamAttemptViewModel
{
    public int AttemptId { get; set; }
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public int RemainingSeconds { get; set; }
    public int AllowedTabSwitchCount { get; set; }
    public int TabSwitchCount { get; set; }
    public int FullscreenExitCount { get; set; }
    public List<AttemptQuestionViewModel> Questions { get; set; } = new();
}
