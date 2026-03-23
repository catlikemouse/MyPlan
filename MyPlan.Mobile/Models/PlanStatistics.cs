namespace MyPlan.Mobile.Models;

public class PlanStatistics
{
    public int TotalPlans { get; set; }
    public int CompletedPlans { get; set; }
    public int PendingPlans { get; set; }
    public double CompletionRate { get; set; }
    public int OverduePlans { get; set; }
    public int DueTodayPlans { get; set; }
    public int HighPriorityPending { get; set; }
    public Dictionary<string, int> ByCategory { get; set; } = new();
    public Dictionary<string, int> ByPriority { get; set; } = new();
    public List<DailyStats> DailyTrend { get; set; } = new();
}

public class DailyStats
{
    public string Date { get; set; } = string.Empty;
    public int Created { get; set; }
    public int Completed { get; set; }
}
