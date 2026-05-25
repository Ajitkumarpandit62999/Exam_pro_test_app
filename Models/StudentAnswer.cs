namespace TCSOnlineExamPortal.Models;

public class StudentAnswer
{
    public int StudentAnswerId { get; set; }
    public int AttemptId { get; set; }
    public int QuestionId { get; set; }
    public string? SelectedOption { get; set; }
    public bool IsMarkedForReview { get; set; }
    public bool IsCorrect { get; set; }
    public decimal MarksAwarded { get; set; }
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;

    public StudentExamAttempt? Attempt { get; set; }
    public Question? Question { get; set; }
}
