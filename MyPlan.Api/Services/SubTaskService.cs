using Dapper;
using Microsoft.Data.Sqlite;
using MyPlan.Api.Models;

namespace MyPlan.Api.Services;

public class SubTaskService : ISubTaskService
{
    private readonly string _connectionString;

    public SubTaskService(IConfiguration configuration)
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "myplan.db");
        _connectionString = $"Data Source={dbPath}";
    }

    public async Task<IEnumerable<SubTask>> GetByPlanIdAsync(int planItemId)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT Id, PlanItemId, Title, IsCompleted, SortOrder, CreatedAt
            FROM SubTasks
            WHERE PlanItemId = @PlanItemId
            ORDER BY SortOrder, Id;
            """;
        return await connection.QueryAsync<SubTask>(sql, new { PlanItemId = planItemId });
    }

    public async Task<SubTask?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT Id, PlanItemId, Title, IsCompleted, SortOrder, CreatedAt
            FROM SubTasks
            WHERE Id = @Id;
            """;
        return await connection.QuerySingleOrDefaultAsync<SubTask>(sql, new { Id = id });
    }

    public async Task<SubTask> CreateAsync(int planItemId, SubTask input)
    {
        using var connection = new SqliteConnection(_connectionString);

        // Get max sort order for this plan
        var maxOrder = await connection.ExecuteScalarAsync<int?>(
            "SELECT MAX(SortOrder) FROM SubTasks WHERE PlanItemId = @PlanItemId",
            new { PlanItemId = planItemId }) ?? 0;

        var newSubTask = new SubTask
        {
            PlanItemId = planItemId,
            Title = input.Title?.Trim() ?? string.Empty,
            IsCompleted = false,
            SortOrder = maxOrder + 1,
            CreatedAt = DateTimeOffset.UtcNow.ToString("O")
        };

        const string sql = """
            INSERT INTO SubTasks (PlanItemId, Title, IsCompleted, SortOrder, CreatedAt)
            VALUES (@PlanItemId, @Title, @IsCompleted, @SortOrder, @CreatedAt);
            SELECT last_insert_rowid();
            """;

        var id = await connection.ExecuteScalarAsync<long>(sql, newSubTask);
        newSubTask.Id = (int)id;
        return newSubTask;
    }

    public async Task<SubTask?> UpdateAsync(int id, SubTask input)
    {
        using var connection = new SqliteConnection(_connectionString);

        const string sql = """
            UPDATE SubTasks
            SET Title = @Title,
                IsCompleted = @IsCompleted,
                SortOrder = @SortOrder
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Title = input.Title?.Trim() ?? string.Empty,
            IsCompleted = input.IsCompleted,
            SortOrder = input.SortOrder
        });

        if (affectedRows == 0) return null;

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "DELETE FROM SubTasks WHERE Id = @Id;";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<SubTask?> ToggleCompletedAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);

        const string sql = """
            UPDATE SubTasks
            SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        if (affectedRows == 0) return null;

        return await GetByIdAsync(id);
    }
}
