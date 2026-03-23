using Dapper;
using Microsoft.Data.Sqlite;
using MyPlan.Api.Models;
using MyPlan.Api.Models.DTOs;

namespace MyPlan.Api.Services;

public class AiService : IAiService
{
    private readonly string _connectionString;
    private readonly ISubTaskService _subTaskService;

    public AiService(IConfiguration configuration, ISubTaskService subTaskService)
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "myplan.db");
        _connectionString = $"Data Source={dbPath}";
        _subTaskService = subTaskService;
    }

    public async Task<AiSuggestionDto> GetSuggestionsAsync(int planId)
    {
        using var connection = new SqliteConnection(_connectionString);

        var plan = await connection.QuerySingleOrDefaultAsync<PlanItem>(
            "SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate FROM PlanItems WHERE Id = @Id",
            new { Id = planId });

        if (plan == null)
            return new AiSuggestionDto { PlanId = planId };

        var suggestions = new List<AiSuggestion>();
        var now = DateTime.UtcNow;

        // Rule 1: High priority + due soon or overdue
        if (plan.Priority == 3 && !plan.IsCompleted && !string.IsNullOrEmpty(plan.DueDate))
        {
            if (DateTime.TryParse(plan.DueDate, out var dueDate))
            {
                var hoursUntilDue = (dueDate - now).TotalHours;
                if (hoursUntilDue <= 0)
                    suggestions.Add(new AiSuggestion { Type = "overdue", Message = "此高优先级计划已逾期，请尽快完成或重新安排时间。", Priority = "danger" });
                else if (hoursUntilDue <= 24)
                    suggestions.Add(new AiSuggestion { Type = "urgent", Message = $"此计划在 {(int)hoursUntilDue} 小时内到期且优先级为高，建议立即处理！", Priority = "danger" });
            }
        }

        // Rule 2: Any overdue plan
        if (!plan.IsCompleted && !string.IsNullOrEmpty(plan.DueDate) && plan.Priority < 3)
        {
            if (DateTime.TryParse(plan.DueDate, out var dueDate) && dueDate < now)
            {
                var daysOverdue = (int)(now - dueDate).TotalDays;
                suggestions.Add(new AiSuggestion { Type = "overdue", Message = $"此计划已逾期 {daysOverdue} 天，建议尽快完成或重新设置截止日期。", Priority = "warning" });
            }
        }

        // Rule 3: High priority without due date
        if (plan.Priority == 3 && !plan.IsCompleted && string.IsNullOrEmpty(plan.DueDate))
            suggestions.Add(new AiSuggestion { Type = "set_due_date", Message = "此高优先级计划尚未设置截止日期，建议设置具体完成期限以提高执行力。", Priority = "warning" });

        // Rule 4: Too many subtasks
        var subTasks = (await _subTaskService.GetByPlanIdAsync(planId)).ToList();
        if (subTasks.Count > 7)
            suggestions.Add(new AiSuggestion { Type = "split", Message = $"此计划包含 {subTasks.Count} 个子任务，建议拆分为多个独立计划。", Priority = "info" });

        // Rule 5: Stale plan (> 14 days, no due date, not completed)
        if (!plan.IsCompleted && DateTime.TryParse(plan.CreatedAt, out var createdAt))
        {
            var daysOld = (now - createdAt).TotalDays;
            if (daysOld > 14 && string.IsNullOrEmpty(plan.DueDate))
                suggestions.Add(new AiSuggestion { Type = "stale", Message = $"此计划已创建 {(int)daysOld} 天尚未完成，建议重新评估是否仍有必要，或设置截止日期推进完成。", Priority = "info" });
        }

        // Rule 6: Subtask progress encouragement
        if (subTasks.Count > 0)
        {
            var completedCount = subTasks.Count(s => s.IsCompleted);
            var rate = (double)completedCount / subTasks.Count * 100;
            if (rate >= 80 && !plan.IsCompleted)
                suggestions.Add(new AiSuggestion { Type = "almost_done", Message = $"子任务已完成 {completedCount}/{subTasks.Count}，已完成 {rate:F0}%，即将完成！", Priority = "info" });
        }

        // Default suggestion if no issues found
        if (suggestions.Count == 0)
            suggestions.Add(new AiSuggestion { Type = "ok", Message = "此计划状态良好，继续保持！", Priority = "info" });

        return new AiSuggestionDto { PlanId = planId, Suggestions = suggestions };
    }

    public async Task SaveFeedbackAsync(int planId, string feedback)
    {
        using var connection = new SqliteConnection(_connectionString);
        await connection.ExecuteAsync(
            "UPDATE PlanItems SET AiFeedback = @Feedback WHERE Id = @Id",
            new { Id = planId, Feedback = feedback });
    }
}
