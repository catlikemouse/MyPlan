using MyPlan.Api.Models;

namespace MyPlan.Api.Services;

public interface ISubTaskService
{
    Task<IEnumerable<SubTask>> GetByPlanIdAsync(int planItemId);
    Task<SubTask?> GetByIdAsync(int id);
    Task<SubTask> CreateAsync(int planItemId, SubTask subTask);
    Task<SubTask?> UpdateAsync(int id, SubTask subTask);
    Task<bool> DeleteAsync(int id);
    Task<SubTask?> ToggleCompletedAsync(int id);
}
