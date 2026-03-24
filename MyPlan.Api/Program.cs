using FluentValidation;
using MyPlan.Api;
using MyPlan.Api.Middleware;
using MyPlan.Api.Services;
using MyPlan.Api.Validators;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// 配置 JSON 选项
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
});

// 注册服务
builder.Services.AddSingleton<DatabaseInitializer>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ISubTaskService, SubTaskService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IAiService, AiService>();

// 添加验证器
builder.Services.AddValidatorsFromAssemblyContaining<PlanItemValidator>();

// 添加 OpenAPI/Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "MyPlan API",
        Version = "v1",
        Description = "计划管理 API"
    });
});

// 添加 CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// 使用 Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MyPlan API v1");
        options.RoutePrefix = string.Empty; // 设置 Swagger UI 为根路径
    });
}

// 使用全局异常处理中间件
app.UseMiddleware<GlobalExceptionMiddleware>();

// 使用 CORS
app.UseCors();

// 初始化数据库
var dbInitializer = app.Services.GetRequiredService<DatabaseInitializer>();
dbInitializer.Initialize();

app.MapGet("/api/plans", async (IPlanService planService,
    string? search, bool? isCompleted, string? category, int? priority,
    string? sortBy, string? sortOrder) =>
{
    var filter = new MyPlan.Api.Models.DTOs.PlanFilterDto
    {
        Search = search,
        IsCompleted = isCompleted,
        Category = category,
        Priority = priority,
        SortBy = sortBy ?? "id",
        SortOrder = sortOrder ?? "desc"
    };
    var items = await planService.GetFilteredAsync(filter);
    return Results.Ok(items);
})
.WithName("GetAllPlans")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取所有计划",
    Description = "返回所有计划项的列表，支持 search/isCompleted/category/priority/sortBy/sortOrder 过滤"
});

app.MapGet("/api/plans/{id:int}", async (int id, IPlanService planService) =>
{
    var item = await planService.GetByIdAsync(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
})
.WithName("GetPlanById")
.WithOpenApi(operation => new(operation)
{
    Summary = "根据 ID 获取计划",
    Description = "返回指定 ID 的计划项"
});

app.MapPost("/api/plans", async (PlanItem input, IPlanService planService, IValidator<PlanItem> validator) =>
{
    var validationResult = await validator.ValidateAsync(input);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    var newItem = await planService.CreateAsync(input);
    return Results.Created($"/api/plans/{newItem.Id}", newItem);
})
.WithName("CreatePlan")
.WithOpenApi(operation => new(operation)
{
    Summary = "创建新计划",
    Description = "创建一个新的计划项"
});

app.MapPut("/api/plans/{id:int}", async (int id, PlanItem input, IPlanService planService, IValidator<PlanItem> validator) =>
{
    var validationResult = await validator.ValidateAsync(input);
    if (!validationResult.IsValid)
    {
        return Results.ValidationProblem(validationResult.ToDictionary());
    }

    var updatedItem = await planService.UpdateAsync(id, input);
    return updatedItem is null ? Results.NotFound() : Results.Ok(updatedItem);
})
.WithName("UpdatePlan")
.WithOpenApi(operation => new(operation)
{
    Summary = "更新计划",
    Description = "更新指定 ID 的计划项"
});

app.MapDelete("/api/plans/{id:int}", async (int id, IPlanService planService) =>
{
    var deleted = await planService.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeletePlan")
.WithOpenApi(operation => new(operation)
{
    Summary = "删除计划",
    Description = "删除指定 ID 的计划项"
});

app.MapPut("/api/plans/{id:int}/toggle", async (int id, IPlanService planService) =>
{
    var item = await planService.ToggleCompletedAsync(id);
    return item is null ? Results.NotFound() : Results.Ok(item);
})
.WithName("TogglePlanCompleted")
.WithOpenApi(operation => new(operation)
{
    Summary = "切换计划完成状态",
    Description = "切换指定 ID 计划项的完成状态"
});

app.MapPatch("/api/plans/{id:int}/priority", async (int id, int priority, IPlanService planService) =>
{
    if (priority < 1 || priority > 3)
    {
        return Results.BadRequest(new { error = "Priority must be between 1 (Low) and 3 (High)" });
    }

    var item = await planService.UpdatePriorityAsync(id, priority);
    return item is null ? Results.NotFound() : Results.Ok(item);
})
.WithName("UpdatePlanPriority")
.WithOpenApi(operation => new(operation)
{
    Summary = "更新计划优先级",
    Description = "更新指定 ID 计划项的优先级 (1=低, 2=中, 3=高)"
});

app.MapPatch("/api/plans/{id:int}/duedate", async (int id, string? dueDate, IPlanService planService) =>
{
    var item = await planService.UpdateDueDateAsync(id, dueDate);
    return item is null ? Results.NotFound() : Results.Ok(item);
})
.WithName("UpdatePlanDueDate")
.WithOpenApi(operation => new(operation)
{
    Summary = "设置截止日期",
    Description = "设置指定 ID 计划项的截止日期 (ISO 8601 格式，传 null 清除)"
});

// Category endpoints
app.MapGet("/api/categories", async (ICategoryService categoryService) =>
{
    var categories = await categoryService.GetAllAsync();
    return Results.Ok(categories);
})
.WithName("GetAllCategories")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取所有分类",
    Description = "返回所有分类列表"
});

app.MapGet("/api/categories/{id:int}", async (int id, ICategoryService categoryService) =>
{
    var category = await categoryService.GetByIdAsync(id);
    return category is null ? Results.NotFound() : Results.Ok(category);
})
.WithName("GetCategoryById")
.WithOpenApi(operation => new(operation)
{
    Summary = "根据 ID 获取分类",
    Description = "返回指定 ID 的分类"
});

app.MapPost("/api/categories", async (MyPlan.Api.Models.Category input, ICategoryService categoryService) =>
{
    var newCategory = await categoryService.CreateAsync(input);
    return Results.Created($"/api/categories/{newCategory.Id}", newCategory);
})
.WithName("CreateCategory")
.WithOpenApi(operation => new(operation)
{
    Summary = "创建新分类",
    Description = "创建一个新的分类"
});

app.MapPut("/api/categories/{id:int}", async (int id, MyPlan.Api.Models.Category input, ICategoryService categoryService) =>
{
    var updatedCategory = await categoryService.UpdateAsync(id, input);
    return updatedCategory is null ? Results.NotFound() : Results.Ok(updatedCategory);
})
.WithName("UpdateCategory")
.WithOpenApi(operation => new(operation)
{
    Summary = "更新分类",
    Description = "更新指定 ID 的分类"
});

app.MapDelete("/api/categories/{id:int}", async (int id, ICategoryService categoryService) =>
{
    var deleted = await categoryService.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteCategory")
.WithOpenApi(operation => new(operation)
{
    Summary = "删除分类",
    Description = "删除指定 ID 的分类"
});

// SubTask endpoints
app.MapGet("/api/plans/{planId:int}/subtasks", async (int planId, ISubTaskService subTaskService) =>
{
    var subtasks = await subTaskService.GetByPlanIdAsync(planId);
    return Results.Ok(subtasks);
})
.WithName("GetSubTasks")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取子任务",
    Description = "获取指定计划的所有子任务"
});

app.MapPost("/api/plans/{planId:int}/subtasks", async (int planId, MyPlan.Api.Models.SubTask input, ISubTaskService subTaskService) =>
{
    var newSubTask = await subTaskService.CreateAsync(planId, input);
    return Results.Created($"/api/subtasks/{newSubTask.Id}", newSubTask);
})
.WithName("CreateSubTask")
.WithOpenApi(operation => new(operation)
{
    Summary = "创建子任务",
    Description = "为指定计划创建新的子任务"
});

app.MapPut("/api/subtasks/{id:int}", async (int id, MyPlan.Api.Models.SubTask input, ISubTaskService subTaskService) =>
{
    var updated = await subTaskService.UpdateAsync(id, input);
    return updated is null ? Results.NotFound() : Results.Ok(updated);
})
.WithName("UpdateSubTask")
.WithOpenApi(operation => new(operation)
{
    Summary = "更新子任务",
    Description = "更新指定 ID 的子任务"
});

app.MapDelete("/api/subtasks/{id:int}", async (int id, ISubTaskService subTaskService) =>
{
    var deleted = await subTaskService.DeleteAsync(id);
    return deleted ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteSubTask")
.WithOpenApi(operation => new(operation)
{
    Summary = "删除子任务",
    Description = "删除指定 ID 的子任务"
});

app.MapPut("/api/subtasks/{id:int}/toggle", async (int id, ISubTaskService subTaskService) =>
{
    var updated = await subTaskService.ToggleCompletedAsync(id);
    return updated is null ? Results.NotFound() : Results.Ok(updated);
})
.WithName("ToggleSubTask")
.WithOpenApi(operation => new(operation)
{
    Summary = "切换子任务完成状态",
    Description = "切换指定 ID 子任务的完成状态"
});

// Statistics endpoints
app.MapGet("/api/statistics/today", async (IStatisticsService statisticsService) =>
{
    var stats = await statisticsService.GetTodayStatisticsAsync();
    return Results.Ok(stats);
})
.WithName("GetTodayStatistics")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取今日统计",
    Description = "获取今日的计划完成统计数据"
});

app.MapGet("/api/statistics", async (IStatisticsService statisticsService, DateTime? startDate, DateTime? endDate) =>
{
    var stats = await statisticsService.GetStatisticsAsync(startDate, endDate);
    return Results.Ok(stats);
})
.WithName("GetStatistics")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取统计数据",
    Description = "获取指定时间范围的计划统计数据"
});

// Reminder endpoints
app.MapGet("/api/plans/reminders/upcoming", async (IPlanService planService) =>
{
    var items = await planService.GetUpcomingRemindersAsync();
    return Results.Ok(items);
})
.WithName("GetUpcomingReminders")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取即将到期提醒",
    Description = "获取 24 小时内到期且已启用提醒的计划"
});

// AI suggestion endpoints
app.MapGet("/api/plans/{id:int}/ai-suggestions", async (int id, IAiService aiService) =>
{
    var suggestions = await aiService.GetSuggestionsAsync(id);
    return Results.Ok(suggestions);
})
.WithName("GetAiSuggestions")
.WithOpenApi(operation => new(operation)
{
    Summary = "获取 AI 建议",
    Description = "获取指定计划的 AI 智能建议"
});

app.MapPost("/api/plans/{id:int}/ai-feedback", async (int id, string feedback, IAiService aiService) =>
{
    await aiService.SaveFeedbackAsync(id, feedback);
    return Results.Ok();
})
.WithName("SaveAiFeedback")
.WithOpenApi(operation => new(operation)
{
    Summary = "保存 AI 反馈",
    Description = "保存用户对 AI 建议的反馈"
});

app.MapGet("/", () => Results.Ok("MyPlan API is running."))
.WithName("HealthCheck")
.WithOpenApi(operation => new(operation)
{
    Summary = "健康检查",
    Description = "检查 API 是否正常运行"
});

app.Run();

