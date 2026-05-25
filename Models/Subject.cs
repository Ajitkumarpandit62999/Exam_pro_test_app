using System.ComponentModel.DataAnnotations;

namespace TCSOnlineExamPortal.Models;

public class Subject
{
    public int SubjectId { get; set; }

    [Required, MaxLength(120)]
    public string SubjectName { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public ICollection<Exam> Exams { get; set; } = new List<Exam>();
    public ICollection<Question> Questions { get; set; } = new List<Question>();
}
