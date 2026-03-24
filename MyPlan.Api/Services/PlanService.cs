using Dapper;
using Microsoft.Data.Sqlite;
using MyPlan.Api.Models.DTOs;

namespace MyPlan.Api.Services;

public class PlanService : IPlanService
{
    private readonly string _connectionString;

    public PlanService(IConfiguration configuration)
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "myplan.db");
        _connectionString = $"Data Source={dbPath}";
    }

    public async Task<IEnumerable<PlanItem>> GetAllAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime
            FROM PlanItems
            ORDER BY Id DESC;
            """;
        return await connection.QueryAsync<PlanItem>(sql);
    }

    public async Task<IEnumerable<PlanItem>> GetFilteredAsync(PlanFilterDto filter)
    {
        using var connection = new SqliteConnection(_connectionString);

        var conditions = new List<string>();
        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            conditions.Add("(Title LIKE @Search OR Content LIKE @Search)");
            parameters.Add("Search", $"%{filter.Search}%");
        }

        if (filter.IsCompleted.HasValue)
        {
            conditions.Add("IsCompleted = @IsCompleted");
            parameters.Add("IsCompleted", filter.IsCompleted.Value ? 1 : 0);
        }

        if (!string.IsNullOrWhiteSpace(filter.Category))
        {
            conditions.Add("Category = @Category");
            parameters.Add("Category", filter.Category);
        }

        if (filter.Priority.HasValue)
        {
            conditions.Add("Priority = @Priority");
            parameters.Add("Priority", filter.Priority.Value);
        }

        var whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : "";

        var allowedSortColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "id", "title", "duedate", "priority", "createdat" };
        var sortColumn = allowedSortColumns.Contains(filter.SortBy ?? "") ? filter.SortBy : "Id";
        var sortOrder = string.Equals(filter.SortOrder, "asc", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";

        var sql = $"""
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate
            FROM PlanItems
            {whereClause}
            ORDER BY {sortColumn} {sortOrder};
            """;

        return await connection.QueryAsync<PlanItem>(sql, parameters);
    }

    public async Task<PlanItem?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime
            FROM PlanItems
            WHERE Id = @Id;
            """;
        return await connection.QuerySingleOrDefaultAsync<PlanItem>(sql, new { Id = id });
    }

    public async Task<PlanItem> CreateAsync(PlanItem input)
    {
        using var connection = new SqliteConnection(_connectionString);

        var newItem = new PlanItem
        {
            Title = input.Title?.Trim() ?? string.Empty,
            Content = input.Content ?? string.Empty,
            CreatedAt = string.IsNullOrWhiteSpace(input.CreatedAt)
                ? DateTimeOffset.UtcNow.ToString("O")
                : input.CreatedAt,
            IsCompleted = input.IsCompleted,
            AiFeedback = input.AiFeedback ?? string.Empty,
            Priority = input.Priority == 0 ? 2 : input.Priority,
            Category = string.IsNullOrWhiteSpace(input.Category) ? "未分类" : input.Category,
            DueDate = input.DueDate,
            ReminderEnabled = input.ReminderEnabled,
            ReminderTime = input.ReminderTime
        };

        const string sql = """
            INSERT INTO PlanItems (Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime)
            VALUES (@Title, @Content, @CreatedAt, @IsCompleted, @AiFeedback, @Priority, @Category, @DueDate, @ReminderEnabled, @ReminderTime);
            SELECT last_insert_rowid();
            """;

        var id = await connection.ExecuteScalarAsync<long>(sql, newItem);
        newItem.Id = (int)id;
        return newItem;
    }

    public async Task<PlanItem?> UpdateAsync(int id, PlanItem input)
    {
        using var connection = new SqliteConnection(_connectionString);

        var updateItem = new PlanItem
        {
            Id = id,
            Title = input.Title?.Trim() ?? string.Empty,
            Content = input.Content ?? string.Empty,
            CreatedAt = string.IsNullOrWhiteSpace(input.CreatedAt)
                ? DateTimeOffset.UtcNow.ToString("O")
                : input.CreatedAt,
            IsCompleted = input.IsCompleted,
            AiFeedback = input.AiFeedback ?? string.Empty,
            Priority = input.Priority == 0 ? 2 : input.Priority,
            Category = string.IsNullOrWhiteSpace(input.Category) ? "未分类" : input.Category,
            DueDate = input.DueDate,
            ReminderEnabled = input.ReminderEnabled,
            ReminderTime = input.ReminderTime
        };

        const string sql = """
            UPDATE PlanItems
            SET Title = @Title,
                Content = @Content,
                CreatedAt = @CreatedAt,
                IsCompleted = @IsCompleted,
                AiFeedback = @AiFeedback,
                Priority = @Priority,
                Category = @Category,
                DueDate = @DueDate,
                ReminderEnabled = @ReminderEnabled,
                ReminderTime = @ReminderTime
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(sql, updateItem);
        return affectedRows == 0 ? null : updateItem;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "DELETE FROM PlanItems WHERE Id = @Id;";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }

    public async Task<PlanItem?> ToggleCompletedAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);

        const string toggleSql = """
            UPDATE PlanItems
            SET IsCompleted = CASE WHEN IsCompleted = 1 THEN 0 ELSE 1 END
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(toggleSql, new { Id = id });
        if (affectedRows == 0)
        {
            return null;
        }

        const string selectSql = """
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime
            FROM PlanItems
            WHERE Id = @Id;
            """;
        return await connection.QuerySingleAsync<PlanItem>(selectSql, new { Id = id });
    }

    public async Task<PlanItem?> UpdatePriorityAsync(int id, int priority)
    {
        using var connection = new SqliteConnection(_connectionString);

        const string updateSql = """
            UPDATE PlanItems
            SET Priority = @Priority
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(updateSql, new { Id = id, Priority = priority });
        if (affectedRows == 0)
        {
            return null;
        }

        const string selectSql = """
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime
            FROM PlanItems
            WHERE Id = @Id;
            """;
        return await connection.QuerySingleAsync<PlanItem>(selectSql, new { Id = id });
    }

    public async Task<PlanItem?> UpdateDueDateAsync(int id, string? dueDate)
    {
        using var connection = new SqliteConnection(_connectionString);

        const string updateSql = """
            UPDATE PlanItems
            SET DueDate = @DueDate
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(updateSql, new { Id = id, DueDate = dueDate });
        if (affectedRows == 0)
        {
            return null;
        }

        const string selectSql = """
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime
            FROM PlanItems
            WHERE Id = @Id;
            """;
        return await connection.QuerySingleAsync<PlanItem>(selectSql, new { Id = id });
    }

    public async Task<IEnumerable<PlanItem>> GetUpcomingRemindersAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        var now = DateTimeOffset.UtcNow.ToString("O");
        var in24h = DateTimeOffset.UtcNow.AddHours(24).ToString("O");
        const string sql = """
            SELECT Id, Title, Content, CreatedAt, IsCompleted, AiFeedback, Priority, Category, DueDate, ReminderEnabled, ReminderTime
            FROM PlanItems
            WHERE ReminderEnabled = 1
              AND IsCompleted = 0
              AND DueDate IS NOT NULL
              AND DueDate >= @Now
              AND DueDate <= @In24h
            ORDER BY DueDate ASC;
            """;
        return await connection.QueryAsync<PlanItem>(sql, new { Now = now, In24h = in24h });
    }
}

