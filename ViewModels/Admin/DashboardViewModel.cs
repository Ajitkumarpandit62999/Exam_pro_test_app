namespace TCSOnlineExamPortal.ViewModels.Admin;

using TCSOnlineExamPortal.ViewModels.Analytics;

public class DashboardViewModel
{
    public int SubjectCount { get; set; }
    public int QuestionCount { get; set; }
    public int ActiveExamCount { get; set; }
    public int StudentCount { get; set; }
    public int AttemptCount { get; set; }
    public int CheatingLogCount { get; set; }
    public List<WeeklyPerformancePoint> WeeklyPerformance { get; set; } = new();
    public List<ScoreDistributionPoint> ScoreDistribution { get; set; } = new();
}
