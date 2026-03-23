namespace MyPlan.Mobile.Models;

public class SubTask
{
    public int Id { get; set; }
    public int PlanItemId { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public int SortOrder { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
}
