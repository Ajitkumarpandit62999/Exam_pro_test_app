using System.ComponentModel.DataAnnotations;
using TCSOnlineExamPortal.Models.Enums;

namespace TCSOnlineExamPortal.Models;

public class Question
{
    public int QuestionId { get; set; }
    public int SubjectId { get; set; }
    public int? ExamId { get; set; }

    [Required]
    public string QuestionText { get; set; } = string.Empty;

    public string? ScenarioText { get; set; }
    public bool IsScenarioBased { get; set; }
    public DifficultyLevel DifficultyLevel { get; set; }

    [Required, MaxLength(1000)]
    public string OptionA { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string OptionB { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string OptionC { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string OptionD { get; set; } = string.Empty;

    [Required, RegularExpression("A|B|C|D")]
    public string CorrectOption { get; set; } = "A";

    public string? Explanation { get; set; }
    public decimal Marks { get; set; } = 1;
    public decimal NegativeMarks { get; set; }
    public bool IsPracticeQuestion { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public Subject? Subject { get; set; }
    public Exam? Exam { get; set; }
    public ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
}
