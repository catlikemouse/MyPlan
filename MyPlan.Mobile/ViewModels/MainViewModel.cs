using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyPlan.Mobile.Models;
using MyPlan.Mobile.Services;
using System.Collections.ObjectModel;

namespace MyPlan.Mobile.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly PlanApiService _apiService;

    [ObservableProperty]
    private ObservableCollection<PlanItem> plans = new();

    [ObservableProperty]
    private ObservableCollection<Category> categories = new();

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private string newPlanTitle = string.Empty;

    [ObservableProperty]
    private string newPlanContent = string.Empty;

    [ObservableProperty]
    private int newPlanPriority = 1; // Default to Medium (index 1)

    [ObservableProperty]
    private int selectedCategoryIndex = 5; // Default to 未分类 (index 5)

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private int filterStatusIndex = 0; // 0=All, 1=Incomplete, 2=Completed

    [ObservableProperty]
    private int filterPriorityIndex = 0; // 0=All, 1=Low, 2=Medium, 3=High

    [ObservableProperty]
    private int filterCategoryIndex = 0; // 0=All, then categories

    [ObservableProperty]
    private ObservableCollection<string> categoryFilterItems = new() { "全部" };

    public MainViewModel()
    {
        _apiService = new PlanApiService();
    }

    [RelayCommand]
    private async Task LoadPlansAsync()
    {
        IsRefreshing = true;
        try
        {
            var categoryList = await _apiService.GetAllCategoriesAsync();
            Categories.Clear();
            CategoryFilterItems.Clear();
            CategoryFilterItems.Add("全部");
            foreach (var cat in categoryList)
            {
                Categories.Add(cat);
                CategoryFilterItems.Add(cat.Name);
            }

            await ApplyFilterAsync();
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task ApplyFilterAsync()
    {
        string? category = FilterCategoryIndex > 0 && FilterCategoryIndex < CategoryFilterItems.Count
            ? CategoryFilterItems[FilterCategoryIndex]
            : null;
        bool? isCompleted = FilterStatusIndex switch { 1 => false, 2 => true, _ => null };
        int? priority = FilterPriorityIndex > 0 ? FilterPriorityIndex : null;

        var planList = await _apiService.GetAllPlansAsync(
            search: string.IsNullOrWhiteSpace(SearchText) ? null : SearchText,
            isCompleted: isCompleted,
            category: category,
            priority: priority);

        Plans.Clear();
        foreach (var plan in planList)
        {
            Plans.Add(plan);
        }
    }

    [RelayCommand]
    private async Task CreatePlanAsync()
    {
        if (string.IsNullOrWhiteSpace(NewPlanTitle))
        {
            await Shell.Current.DisplayAlert("错误", "标题不能为空", "确定");
            return;
        }

        var selectedCategory = SelectedCategoryIndex >= 0 && SelectedCategoryIndex < Categories.Count
            ? Categories[SelectedCategoryIndex].Name
            : "未分类";

        var newPlan = new PlanItem
        {
            Title = NewPlanTitle,
            Content = NewPlanContent,
            CreatedAt = DateTimeOffset.UtcNow.ToString("O"),
            IsCompleted = false,
            Priority = NewPlanPriority + 1, // Convert picker index (0-2) to priority (1-3)
            Category = selectedCategory
        };

        var created = await _apiService.CreatePlanAsync(newPlan);
        if (created != null)
        {
            Plans.Insert(0, created);
            NewPlanTitle = string.Empty;
            NewPlanContent = string.Empty;
            NewPlanPriority = 1; // Reset to Medium
            await Shell.Current.DisplayAlert("成功", "计划创建成功", "确定");
        }
        else
        {
            await Shell.Current.DisplayAlert("错误", "创建计划失败", "确定");
        }
    }

    [RelayCommand]
    private async Task ToggleCompletedAsync(PlanItem plan)
    {
        var updated = await _apiService.TogglePlanCompletedAsync(plan.Id);
        if (updated != null)
        {
            var index = Plans.IndexOf(plan);
            if (index >= 0)
            {
                Plans[index] = updated;
            }
        }
    }

    [RelayCommand]
    private async Task DeletePlanAsync(PlanItem plan)
    {
        var confirm = await Shell.Current.DisplayAlert(
            "确认",
            $"确定要删除计划 \"{plan.Title}\" 吗？",
            "确定",
            "取消");

        if (confirm)
        {
            var success = await _apiService.DeletePlanAsync(plan.Id);
            if (success)
            {
                Plans.Remove(plan);
            }
            else
            {
                await Shell.Current.DisplayAlert("错误", "删除计划失败", "确定");
            }
        }
    }

    [RelayCommand]
    private async Task OpenPlanDetailAsync(PlanItem plan)
    {
        await Shell.Current.Navigation.PushAsync(new Views.PlanDetailPage(plan));
        // Reload plans after returning from detail page
        await ApplyFilterAsync();
    }
}
