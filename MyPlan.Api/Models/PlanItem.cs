namespace MyPlan.Api;

public class PlanItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public string AiFeedback { get; set; } = string.Empty;
    public int Priority { get; set; } = 2; // 1=Low, 2=Medium, 3=High
    public string Category { get; set; } = "未分类";
    public string? DueDate { get; set; }
    public bool ReminderEnabled { get; set; }
    public string? ReminderTime { get; set; }
}
