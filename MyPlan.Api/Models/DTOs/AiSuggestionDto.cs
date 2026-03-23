namespace MyPlan.Api.Models.DTOs;

public class AiSuggestionDto
{
    public int PlanId { get; set; }
    public List<AiSuggestion> Suggestions { get; set; } = new();
}

public class AiSuggestion
{
    public string Type { get; set; } = string.Empty; // urgent, overdue, split, stale, set_due_date
    public string Message { get; set; } = string.Empty;
    public string Priority { get; set; } = "info"; // info, warning, danger
}
