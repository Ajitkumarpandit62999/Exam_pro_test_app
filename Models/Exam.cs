using System.ComponentModel.DataAnnotations;

namespace TCSOnlineExamPortal.Models;

public class Exam
{
    public int ExamId { get; set; }

    public int SubjectId { get; set; }

    [Required, MaxLength(180)]
    public string ExamTitle { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Range(1, 600)]
    public int DurationInMinutes { get; set; }

    [Range(1, 10000)]
    public decimal TotalMarks { get; set; }

    [Range(0, 10000)]
    public decimal PassingMarks { get; set; }

    public bool NegativeMarkingEnabled { get; set; }

    [Range(0, 100)]
    public int AllowedTabSwitchCount { get; set; } = 3;

    public bool IsActive { get; set; } = true;

    public bool AllowMultipleAttempts { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public Subject? Subject { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<StudentExamAttempt> Attempts { get; set; } = new List<StudentExamAttempt>();
}
