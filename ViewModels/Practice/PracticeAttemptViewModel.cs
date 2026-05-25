using TCSOnlineExamPortal.ViewModels.Exam;

namespace TCSOnlineExamPortal.ViewModels.Practice;

public class PracticeAttemptViewModel
{
    public int PracticeAttemptId { get; set; }
    public List<AttemptQuestionViewModel> Questions { get; set; } = new();
}
