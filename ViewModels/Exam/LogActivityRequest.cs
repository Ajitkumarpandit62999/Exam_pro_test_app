namespace TCSOnlineExamPortal.ViewModels.Exam;

public class LogActivityRequest
{
    public int AttemptId { get; set; }
    public string ActivityType { get; set; } = string.Empty;
    public string ActivityDescription { get; set; } = string.Empty;
}
