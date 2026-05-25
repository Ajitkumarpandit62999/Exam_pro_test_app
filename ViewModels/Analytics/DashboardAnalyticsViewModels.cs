namespace TCSOnlineExamPortal.ViewModels.Analytics;

public class WeeklyPerformancePoint
{
    public string Label { get; set; } = string.Empty;
    public int AttemptCount { get; set; }
    public decimal AveragePercentage { get; set; }
}

public class ScoreDistributionPoint
{
    public string Label { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}
