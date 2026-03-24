using MyPlan.Api.Models.DTOs;

namespace MyPlan.Api.Services;

public interface IPlanService
{
    Task<IEnumerable<PlanItem>> GetAllAsync();
    Task<IEnumerable<PlanItem>> GetFilteredAsync(PlanFilterDto filter);
    Task<PlanItem?> GetByIdAsync(int id);
    Task<PlanItem> CreateAsync(PlanItem item);
    Task<PlanItem?> UpdateAsync(int id, PlanItem item);
    Task<bool> DeleteAsync(int id);
    Task<PlanItem?> ToggleCompletedAsync(int id);
    Task<PlanItem?> UpdatePriorityAsync(int id, int priority);
    Task<PlanItem?> UpdateDueDateAsync(int id, string? dueDate);
    Task<IEnumerable<PlanItem>> GetUpcomingRemindersAsync();
}
