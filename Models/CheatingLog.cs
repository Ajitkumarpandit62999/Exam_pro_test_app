using System.ComponentModel.DataAnnotations;
using TCSOnlineExamPortal.Models.Identity;

namespace TCSOnlineExamPortal.Models;

public class CheatingLog
{
    public int LogId { get; set; }
    public int AttemptId { get; set; }
    public string StudentId { get; set; } = string.Empty;
    public int ExamId { get; set; }

    [MaxLength(80)]
    public string ActivityType { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string ActivityDescription { get; set; } = string.Empty;

    public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

    public StudentExamAttempt? Attempt { get; set; }
    public ApplicationUser? Student { get; set; }
}
