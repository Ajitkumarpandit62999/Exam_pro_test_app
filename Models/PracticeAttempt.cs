using TCSOnlineExamPortal.Models.Enums;
using TCSOnlineExamPortal.Models.Identity;

namespace TCSOnlineExamPortal.Models;

public class PracticeAttempt
{
    public int PracticeAttemptId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public DifficultyLevel DifficultyLevel { get; set; }
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    public decimal Score { get; set; }
    public int TotalQuestions { get; set; }

    public ApplicationUser? Student { get; set; }
    public ICollection<PracticeAnswer> PracticeAnswers { get; set; } = new List<PracticeAnswer>();
}
