namespace TCSOnlineExamPortal.ViewModels.Exam;

public class ExamCardViewModel
{
    public int ExamId { get; set; }
    public string ExamTitle { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DurationInMinutes { get; set; }
    public decimal TotalMarks { get; set; }
    public decimal PassingMarks { get; set; }
    public bool AlreadyAttempted { get; set; }
    public bool CanAttempt { get; set; }
}
