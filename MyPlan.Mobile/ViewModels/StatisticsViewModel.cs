using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyPlan.Mobile.Models;
using MyPlan.Mobile.Services;
using System.Collections.ObjectModel;

namespace MyPlan.Mobile.ViewModels;

public partial class StatisticsViewModel : ObservableObject
{
    private readonly PlanApiService _apiService;

    [ObservableProperty]
    private int totalPlans;

    [ObservableProperty]
    private int completedPlans;

    [ObservableProperty]
    private int pendingPlans;

    [ObservableProperty]
    private double completionRate;

    [ObservableProperty]
    private int overduePlans;

    [ObservableProperty]
    private int dueTodayPlans;

    [ObservableProperty]
    private int highPriorityPending;

    [ObservableProperty]
    private ObservableCollection<CategoryStat> categoryStats = new();

    [ObservableProperty]
    private ObservableCollection<PriorityStat> priorityStats = new();

    [ObservableProperty]
    private ObservableCollection<ChartItem> categoryChartData = new();

    [ObservableProperty]
    private ObservableCollection<ChartItem> priorityChartData = new();

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private string completionRateText = "0%";

    public StatisticsViewModel()
    {
        _apiService = new PlanApiService();
    }

    [RelayCommand]
    private async Task LoadStatisticsAsync()
    {
        IsLoading = true;
        try
        {
            var stats = await _apiService.GetStatisticsAsync();
            if (stats != null)
            {
                TotalPlans = stats.TotalPlans;
                CompletedPlans = stats.CompletedPlans;
                PendingPlans = stats.PendingPlans;
                CompletionRate = stats.CompletionRate;
                OverduePlans = stats.OverduePlans;
                DueTodayPlans = stats.DueTodayPlans;
                HighPriorityPending = stats.HighPriorityPending;
                CompletionRateText = $"{stats.CompletionRate:F1}%";

                CategoryStats.Clear();
                CategoryChartData.Clear();
                int maxCat = stats.ByCategory.Values.Count > 0 ? stats.ByCategory.Values.Max() : 1;
                foreach (var kv in stats.ByCategory)
                {
                    CategoryStats.Add(new CategoryStat { Name = kv.Key, Count = kv.Value });
                    CategoryChartData.Add(new ChartItem
                    {
                        Name = kv.Key,
                        Count = kv.Value,
                        Ratio = maxCat > 0 ? (double)kv.Value / maxCat : 0,
                        Color = Color.FromArgb("#512BD4")
                    });
                }

                PriorityStats.Clear();
                PriorityChartData.Clear();
                int maxPri = stats.ByPriority.Values.Count > 0 ? stats.ByPriority.Values.Max() : 1;
                var priorityColors = new Dictionary<string, Color>
                {
                    ["高"] = Colors.Red,
                    ["中"] = Colors.Orange,
                    ["低"] = Colors.Gray
                };
                foreach (var kv in stats.ByPriority)
                {
                    PriorityStats.Add(new PriorityStat { Level = kv.Key, Count = kv.Value });
                    PriorityChartData.Add(new ChartItem
                    {
                        Name = kv.Key,
                        Count = kv.Value,
                        Ratio = maxPri > 0 ? (double)kv.Value / maxPri : 0,
                        Color = priorityColors.TryGetValue(kv.Key, out var c) ? c : Colors.Gray
                    });
                }
            }
        }
        finally
        {
            IsLoading = false;
        }
    }
}

public class CategoryStat
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class PriorityStat
{
    public string Level { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class ChartItem
{
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Ratio { get; set; }
    public Color Color { get; set; } = Colors.Gray;
}
