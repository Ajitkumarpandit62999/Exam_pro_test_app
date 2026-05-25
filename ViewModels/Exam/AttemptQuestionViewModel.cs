namespace TCSOnlineExamPortal.ViewModels.Exam;

public class AttemptQuestionViewModel
{
    public int QuestionId { get; set; }
    public int Number { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string? ScenarioText { get; set; }
    public string OptionA { get; set; } = string.Empty;
    public string OptionB { get; set; } = string.Empty;
    public string OptionC { get; set; } = string.Empty;
    public string OptionD { get; set; } = string.Empty;
    public string? SelectedOption { get; set; }
    public bool IsMarkedForReview { get; set; }
}
