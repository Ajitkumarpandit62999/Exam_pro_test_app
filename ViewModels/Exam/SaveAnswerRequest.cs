namespace TCSOnlineExamPortal.ViewModels.Exam;

public class SaveAnswerRequest
{
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public string? SelectedOption { get; set; }
    public bool IsMarkedForReview { get; set; }
}
