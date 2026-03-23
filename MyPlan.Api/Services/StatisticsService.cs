using Dapper;
using Microsoft.Data.Sqlite;
using MyPlan.Api.Models;

namespace MyPlan.Api.Services;

public class StatisticsService : IStatisticsService
{
    private readonly string _connectionString;

    public StatisticsService(IConfiguration configuration)
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "myplan.db");
        _connectionString = $"Data Source={dbPath}";
    }

    public async Task<PlanStatistics> GetTodayStatisticsAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await GetStatisticsAsync(today, today.AddDays(1).AddSeconds(-1));
    }

    public async Task<PlanStatistics> GetStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        using var connection = new SqliteConnection(_connectionString);

        var now = DateTime.UtcNow;
        var todayStr = now.Date.ToString("yyyy-MM-dd");

        // Total and completion stats
        const string totalSql = """
            SELECT
                COUNT(*) AS TotalPlans,
                SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END) AS CompletedPlans,
                SUM(CASE WHEN IsCompleted = 0 THEN 1 ELSE 0 END) AS PendingPlans,
                SUM(CASE WHEN IsCompleted = 0 AND DueDate IS NOT NULL AND DueDate < @Now THEN 1 ELSE 0 END) AS OverduePlans,
                SUM(CASE WHEN IsCompleted = 0 AND DueDate IS NOT NULL AND DueDate >= @Today AND DueDate < @Tomorrow THEN 1 ELSE 0 END) AS DueTodayPlans,
                SUM(CASE WHEN IsCompleted = 0 AND Priority = 3 THEN 1 ELSE 0 END) AS HighPriorityPending
            FROM PlanItems;
            """;

        var totals = await connection.QuerySingleAsync(totalSql, new
        {
            Now = now.ToString("O"),
            Today = now.Date.ToString("O"),
            Tomorrow = now.Date.AddDays(1).ToString("O")
        });

        // By category
        const string categorySql = """
            SELECT Category, COUNT(*) AS Count
            FROM PlanItems
            GROUP BY Category
            ORDER BY Count DESC;
            """;
        var categoryRows = await connection.QueryAsync(categorySql);

        // By priority
        const string prioritySql = """
            SELECT Priority, COUNT(*) AS Count
            FROM PlanItems
            GROUP BY Priority
            ORDER BY Priority;
            """;
        var priorityRows = await connection.QueryAsync(prioritySql);

        // Daily trend (last 7 days)
        const string trendSql = """
            SELECT
                DATE(CreatedAt) AS Date,
                COUNT(*) AS Created,
                SUM(CASE WHEN IsCompleted = 1 THEN 1 ELSE 0 END) AS Completed
            FROM PlanItems
            WHERE CreatedAt >= @SevenDaysAgo
            GROUP BY DATE(CreatedAt)
            ORDER BY Date;
            """;
        var trendRows = await connection.QueryAsync(trendSql, new
        {
            SevenDaysAgo = now.AddDays(-7).ToString("O")
        });

        int total = (int)(totals.TotalPlans ?? 0);
        int completed = (int)(totals.CompletedPlans ?? 0);

        var stats = new PlanStatistics
        {
            TotalPlans = total,
            CompletedPlans = completed,
            PendingPlans = (int)(totals.PendingPlans ?? 0),
            CompletionRate = total > 0 ? Math.Round((double)completed / total * 100, 1) : 0,
            OverduePlans = (int)(totals.OverduePlans ?? 0),
            DueTodayPlans = (int)(totals.DueTodayPlans ?? 0),
            HighPriorityPending = (int)(totals.HighPriorityPending ?? 0),
            ByCategory = categoryRows.ToDictionary(
                row => (string)row.Category,
                row => (int)row.Count),
            ByPriority = priorityRows.ToDictionary(
                row => PriorityLabel((int)row.Priority),
                row => (int)row.Count),
            DailyTrend = trendRows.Select(row => new DailyStats
            {
                Date = (string)row.Date,
                Created = (int)row.Created,
                Completed = (int)row.Completed
            }).ToList()
        };

        return stats;
    }

    private static string PriorityLabel(int priority) => priority switch
    {
        1 => "低",
        2 => "中",
        3 => "高",
        _ => "未知"
    };
}
