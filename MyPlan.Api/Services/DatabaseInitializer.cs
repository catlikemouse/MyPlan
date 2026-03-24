using Dapper;
using Microsoft.Data.Sqlite;

namespace MyPlan.Api.Services;

public class DatabaseInitializer
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<DatabaseInitializer> _logger;

    public DatabaseInitializer(IConfiguration configuration, ILogger<DatabaseInitializer> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public void Initialize()
    {
        var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "myplan.db");
        var connectionString = $"Data Source={dbPath}";
        var dbExists = File.Exists(dbPath);

        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        // Get current schema version
        var version = connection.ExecuteScalar<int>("PRAGMA user_version");

        const string createTableSql = """
            CREATE TABLE IF NOT EXISTS PlanItems (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Content TEXT NOT NULL,
                CreatedAt TEXT NOT NULL,
                IsCompleted INTEGER NOT NULL DEFAULT 0,
                AiFeedback TEXT NOT NULL DEFAULT ''
            );
            """;

        connection.Execute(createTableSql);

        // Migration v1: Add Priority column
        if (version < 1)
        {
            _logger.LogInformation("Running migration v1: Adding Priority column");
            connection.Execute("ALTER TABLE PlanItems ADD COLUMN Priority INTEGER NOT NULL DEFAULT 2");
            connection.Execute("PRAGMA user_version = 1");
        }

        // Migration v2: Add Category column and create Categories table
        if (version < 2)
        {
            _logger.LogInformation("Running migration v2: Adding Category system");

            // Add Category column to PlanItems
            connection.Execute("ALTER TABLE PlanItems ADD COLUMN Category TEXT NOT NULL DEFAULT '未分类'");

            // Create Categories table
            const string createCategoriesTable = """
                CREATE TABLE IF NOT EXISTS Categories (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL UNIQUE,
                    Color TEXT NOT NULL,
                    Icon TEXT,
                    SortOrder INTEGER NOT NULL DEFAULT 0
                );
                """;
            connection.Execute(createCategoriesTable);

            // Insert default categories
            const string insertDefaults = """
                INSERT OR IGNORE INTO Categories (Name, Color, SortOrder) VALUES
                ('工作', '#FF6B6B', 1),
                ('学习', '#4ECDC4', 2),
                ('生活', '#95E1D3', 3),
                ('健康', '#F38181', 4),
                ('娱乐', '#AA96DA', 5),
                ('未分类', '#999999', 99);
                """;
            connection.Execute(insertDefaults);

            connection.Execute("PRAGMA user_version = 2");
        }

        // Migration v3: Add DueDate column
        if (version < 3)
        {
            _logger.LogInformation("Running migration v3: Adding DueDate column");
            connection.Execute("ALTER TABLE PlanItems ADD COLUMN DueDate TEXT");
            connection.Execute("PRAGMA user_version = 3");
        }

        // Migration v4: Create SubTasks table
        if (version < 4)
        {
            _logger.LogInformation("Running migration v4: Creating SubTasks table");
            const string createSubTasksTable = """
                CREATE TABLE IF NOT EXISTS SubTasks (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    PlanItemId INTEGER NOT NULL,
                    Title TEXT NOT NULL,
                    IsCompleted INTEGER NOT NULL DEFAULT 0,
                    SortOrder INTEGER NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL,
                    FOREIGN KEY (PlanItemId) REFERENCES PlanItems(Id) ON DELETE CASCADE
                );
                """;
            connection.Execute(createSubTasksTable);
            connection.Execute("PRAGMA user_version = 4");
        }

        // Migration v5: Add ReminderEnabled and ReminderTime columns
        if (version < 5)
        {
            _logger.LogInformation("Running migration v5: Adding Reminder columns");
            connection.Execute("ALTER TABLE PlanItems ADD COLUMN ReminderEnabled INTEGER NOT NULL DEFAULT 0");
            connection.Execute("ALTER TABLE PlanItems ADD COLUMN ReminderTime TEXT");
            connection.Execute("PRAGMA user_version = 5");
        }

        if (!dbExists)
        {
            _logger.LogInformation("SQLite database created at: {DbPath}", dbPath);
        }
    }
}
