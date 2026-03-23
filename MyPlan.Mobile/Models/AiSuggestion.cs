namespace MyPlan.Mobile.Models;

public class AiSuggestionDto
{
    public int PlanId { get; set; }
    public List<AiSuggestion> Suggestions { get; set; } = new();
}

public class AiSuggestion
{
    public string Type { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Priority { get; set; } = "info"; // info, warning, danger

    public Color PriorityColor => Priority switch
    {
        "danger" => Color.FromArgb("#FF6B6B"),
        "warning" => Color.FromArgb("#FFC107"),
        _ => Color.FromArgb("#4ECDC4")
    };
}
