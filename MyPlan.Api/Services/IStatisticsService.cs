using MyPlan.Api.Models;

namespace MyPlan.Api.Services;

public interface IStatisticsService
{
    Task<PlanStatistics> GetStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null);
    Task<PlanStatistics> GetTodayStatisticsAsync();
}
