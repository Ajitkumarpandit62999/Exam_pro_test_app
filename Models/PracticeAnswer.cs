namespace TCSOnlineExamPortal.Models;

public class PracticeAnswer
{
    public int PracticeAnswerId { get; set; }
    public int PracticeAttemptId { get; set; }
    public int QuestionId { get; set; }
    public string? SelectedOption { get; set; }
    public bool IsCorrect { get; set; }

    public PracticeAttempt? PracticeAttempt { get; set; }
    public Question? Question { get; set; }
}
