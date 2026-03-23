namespace MyPlan.Api.Models.DTOs;

public class PlanFilterDto
{
    public string? Search { get; set; }
    public bool? IsCompleted { get; set; }
    public string? Category { get; set; }
    public int? Priority { get; set; }
    public string SortBy { get; set; } = "id"; // id, title, duedate, priority, createdat
    public string SortOrder { get; set; } = "desc"; // asc, desc
}
