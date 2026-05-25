using TCSOnlineExamPortal.Models.Enums;

namespace TCSOnlineExamPortal.ViewModels.Practice;

public class PracticeSelectionViewModel
{
    public DifficultyLevel DifficultyLevel { get; set; }
    public Dictionary<DifficultyLevel, int> AvailableCounts { get; set; } = new();
    public List<PracticeSubjectOption> Subjects { get; set; } = new();
}

public class PracticeSubjectOption
{
    public int SubjectId { get; set; }
    public string SubjectName { get; set; } = string.Empty;
    public int QuestionCount { get; set; }
}
