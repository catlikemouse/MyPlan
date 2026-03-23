namespace MyPlan.Api.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#512BD4"; // Default purple
    public string? Icon { get; set; }
    public int SortOrder { get; set; }
}
