using Dapper;
using Microsoft.Data.Sqlite;
using MyPlan.Api.Models;

namespace MyPlan.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly string _connectionString;

    public CategoryService(IConfiguration configuration)
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "myplan.db");
        _connectionString = $"Data Source={dbPath}";
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT Id, Name, Color, Icon, SortOrder
            FROM Categories
            ORDER BY SortOrder, Name;
            """;
        return await connection.QueryAsync<Category>(sql);
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = """
            SELECT Id, Name, Color, Icon, SortOrder
            FROM Categories
            WHERE Id = @Id;
            """;
        return await connection.QuerySingleOrDefaultAsync<Category>(sql, new { Id = id });
    }

    public async Task<Category> CreateAsync(Category input)
    {
        using var connection = new SqliteConnection(_connectionString);

        var newCategory = new Category
        {
            Name = input.Name?.Trim() ?? string.Empty,
            Color = input.Color ?? "#512BD4",
            Icon = input.Icon,
            SortOrder = input.SortOrder
        };

        const string sql = """
            INSERT INTO Categories (Name, Color, Icon, SortOrder)
            VALUES (@Name, @Color, @Icon, @SortOrder);
            SELECT last_insert_rowid();
            """;

        var id = await connection.ExecuteScalarAsync<long>(sql, newCategory);
        newCategory.Id = (int)id;
        return newCategory;
    }

    public async Task<Category?> UpdateAsync(int id, Category input)
    {
        using var connection = new SqliteConnection(_connectionString);

        var updateCategory = new Category
        {
            Id = id,
            Name = input.Name?.Trim() ?? string.Empty,
            Color = input.Color ?? "#512BD4",
            Icon = input.Icon,
            SortOrder = input.SortOrder
        };

        const string sql = """
            UPDATE Categories
            SET Name = @Name,
                Color = @Color,
                Icon = @Icon,
                SortOrder = @SortOrder
            WHERE Id = @Id;
            """;

        var affectedRows = await connection.ExecuteAsync(sql, updateCategory);
        return affectedRows == 0 ? null : updateCategory;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        const string sql = "DELETE FROM Categories WHERE Id = @Id;";
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}
