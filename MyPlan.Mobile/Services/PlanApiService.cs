using System.Net.Http.Json;
using MyPlan.Mobile.Models;

namespace MyPlan.Mobile.Services;

public class PlanApiService
{
    private readonly HttpClient _httpClient;
    // 雷电模拟器可以直接访问主机的 localhost
    private const string BaseUrl = "http://localhost:5247";

    public PlanApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(BaseUrl)
        };
    }

    public async Task<List<PlanItem>> GetAllPlansAsync(
        string? search = null, bool? isCompleted = null,
        string? category = null, int? priority = null,
        string sortBy = "id", string sortOrder = "desc")
    {
        try
        {
            var queryParams = new List<string>();
            if (!string.IsNullOrWhiteSpace(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");
            if (isCompleted.HasValue) queryParams.Add($"isCompleted={isCompleted.Value.ToString().ToLower()}");
            if (!string.IsNullOrWhiteSpace(category)) queryParams.Add($"category={Uri.EscapeDataString(category)}");
            if (priority.HasValue) queryParams.Add($"priority={priority.Value}");
            queryParams.Add($"sortBy={sortBy}");
            queryParams.Add($"sortOrder={sortOrder}");

            var url = "/api/plans?" + string.Join("&", queryParams);
            var response = await _httpClient.GetFromJsonAsync<List<PlanItem>>(url);
            return response ?? new List<PlanItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取计划列表失败: {ex.Message}");
            return new List<PlanItem>();
        }
    }

    public async Task<PlanItem?> GetPlanByIdAsync(int id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<PlanItem>($"/api/plans/{id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取计划详情失败: {ex.Message}");
            return null;
        }
    }

    public async Task<PlanItem?> CreatePlanAsync(PlanItem plan)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/plans", plan);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<PlanItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"创建计划失败: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> UpdatePlanAsync(int id, PlanItem plan)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/plans/{id}", plan);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"更新计划失败: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeletePlanAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/plans/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"删除计划失败: {ex.Message}");
            return false;
        }
    }

    public async Task<PlanItem?> TogglePlanCompletedAsync(int id)
    {
        try
        {
            var response = await _httpClient.PutAsync($"/api/plans/{id}/toggle", null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<PlanItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"切换计划状态失败: {ex.Message}");
            return null;
        }
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<Category>>("/api/categories");
            return response ?? new List<Category>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取分类列表失败: {ex.Message}");
            return new List<Category>();
        }
    }

    public async Task<Category?> CreateCategoryAsync(Category category)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("/api/categories", category);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Category>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"创建分类失败: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> UpdatePlanPriorityAsync(int id, int priority)
    {
        try
        {
            var response = await _httpClient.PatchAsync($"/api/plans/{id}/priority?priority={priority}", null);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"更新优先级失败: {ex.Message}");
            return false;
        }
    }

    public async Task<List<SubTask>> GetSubTasksAsync(int planId)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<SubTask>>($"/api/plans/{planId}/subtasks");
            return response ?? new List<SubTask>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取子任务失败: {ex.Message}");
            return new List<SubTask>();
        }
    }

    public async Task<SubTask?> CreateSubTaskAsync(int planId, string title)
    {
        try
        {
            var subTask = new SubTask { Title = title };
            var response = await _httpClient.PostAsJsonAsync($"/api/plans/{planId}/subtasks", subTask);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SubTask>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"创建子任务失败: {ex.Message}");
            return null;
        }
    }

    public async Task<SubTask?> ToggleSubTaskAsync(int id)
    {
        try
        {
            var response = await _httpClient.PutAsync($"/api/subtasks/{id}/toggle", null);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<SubTask>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"切换子任务状态失败: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> DeleteSubTaskAsync(int id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"/api/subtasks/{id}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"删除子任务失败: {ex.Message}");
            return false;
        }
    }

    public async Task<PlanStatistics?> GetStatisticsAsync()
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<PlanStatistics>("/api/statistics");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取统计数据失败: {ex.Message}");
            return null;
        }
    }

    public async Task<AiSuggestionDto?> GetAiSuggestionsAsync(int planId)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<AiSuggestionDto>($"/api/plans/{planId}/ai-suggestions");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取 AI 建议失败: {ex.Message}");
            return null;
        }
    }

    public async Task<List<PlanItem>> GetUpcomingRemindersAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<PlanItem>>("/api/plans/reminders/upcoming");
            return response ?? new List<PlanItem>();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"获取提醒失败: {ex.Message}");
            return new List<PlanItem>();
        }
    }
}
