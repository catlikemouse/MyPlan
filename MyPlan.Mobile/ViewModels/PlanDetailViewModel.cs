using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyPlan.Mobile.Models;
using MyPlan.Mobile.Services;
using System.Collections.ObjectModel;

namespace MyPlan.Mobile.ViewModels;

public partial class PlanDetailViewModel : ObservableObject
{
    private readonly PlanApiService _apiService;
    private PlanItem? _originalPlan;

    [ObservableProperty]
    private int planId;

    [ObservableProperty]
    private string title = string.Empty;

    [ObservableProperty]
    private string content = string.Empty;

    [ObservableProperty]
    private int priorityIndex = 1;

    [ObservableProperty]
    private string category = "未分类";

    [ObservableProperty]
    private int selectedCategoryIndex;

    [ObservableProperty]
    private ObservableCollection<Category> categories = new();

    [ObservableProperty]
    private DateTime? dueDate;

    [ObservableProperty]
    private bool hasDueDate;

    [ObservableProperty]
    private bool reminderEnabled;

    [ObservableProperty]
    private TimeSpan reminderTime = new TimeSpan(9, 0, 0);

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private ObservableCollection<SubTask> subTasks = new();

    [ObservableProperty]
    private string newSubTaskTitle = string.Empty;

    [ObservableProperty]
    private ObservableCollection<AiSuggestion> aiSuggestions = new();

    [ObservableProperty]
    private bool hasAiSuggestions;

    public int CompletedSubTasks => SubTasks.Count(s => s.IsCompleted);
    public int TotalSubTasks => SubTasks.Count;

    public PlanDetailViewModel()
    {
        _apiService = new PlanApiService();
    }

    public async Task LoadAsync(PlanItem plan)
    {
        _originalPlan = plan;
        PlanId = plan.Id;
        Title = plan.Title;
        Content = plan.Content;
        PriorityIndex = plan.Priority - 1;
        Category = plan.Category;

        if (!string.IsNullOrEmpty(plan.DueDate))
        {
            DueDate = DateTime.Parse(plan.DueDate);
            HasDueDate = true;
        }
        else
        {
            DueDate = DateTime.Today.AddDays(7);
            HasDueDate = false;
        }

        ReminderEnabled = plan.ReminderEnabled;
        if (!string.IsNullOrEmpty(plan.ReminderTime) && TimeSpan.TryParse(plan.ReminderTime, out var rt))
            ReminderTime = rt;

        var categoryList = await _apiService.GetAllCategoriesAsync();
        Categories.Clear();
        foreach (var cat in categoryList)
        {
            Categories.Add(cat);
        }

        for (int i = 0; i < Categories.Count; i++)
        {
            if (Categories[i].Name == plan.Category)
            {
                SelectedCategoryIndex = i;
                break;
            }
        }

        await LoadSubTasksAsync();
        await LoadAiSuggestionsAsync();
    }

    private async Task LoadAiSuggestionsAsync()
    {
        var result = await _apiService.GetAiSuggestionsAsync(PlanId);
        AiSuggestions.Clear();
        if (result?.Suggestions != null)
        {
            foreach (var s in result.Suggestions)
                AiSuggestions.Add(s);
        }
        HasAiSuggestions = AiSuggestions.Count > 0;
    }

    private async Task LoadSubTasksAsync()
    {
        var subTaskList = await _apiService.GetSubTasksAsync(PlanId);
        SubTasks.Clear();
        foreach (var st in subTaskList)
        {
            SubTasks.Add(st);
        }
        OnPropertyChanged(nameof(CompletedSubTasks));
        OnPropertyChanged(nameof(TotalSubTasks));
    }

    [RelayCommand]
    private async Task AddSubTaskAsync()
    {
        if (string.IsNullOrWhiteSpace(NewSubTaskTitle)) return;

        var created = await _apiService.CreateSubTaskAsync(PlanId, NewSubTaskTitle);
        if (created != null)
        {
            SubTasks.Add(created);
            NewSubTaskTitle = string.Empty;
            OnPropertyChanged(nameof(TotalSubTasks));
        }
    }

    [RelayCommand]
    private async Task ToggleSubTaskAsync(SubTask subTask)
    {
        var updated = await _apiService.ToggleSubTaskAsync(subTask.Id);
        if (updated != null)
        {
            var index = SubTasks.IndexOf(subTask);
            if (index >= 0)
            {
                SubTasks[index] = updated;
                OnPropertyChanged(nameof(CompletedSubTasks));
            }
        }
    }

    [RelayCommand]
    private async Task DeleteSubTaskAsync(SubTask subTask)
    {
        var success = await _apiService.DeleteSubTaskAsync(subTask.Id);
        if (success)
        {
            SubTasks.Remove(subTask);
            OnPropertyChanged(nameof(CompletedSubTasks));
            OnPropertyChanged(nameof(TotalSubTasks));
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Title))
        {
            await Shell.Current.DisplayAlert("错误", "标题不能为空", "确定");
            return;
        }

        IsBusy = true;
        try
        {
            var selectedCategory = SelectedCategoryIndex >= 0 && SelectedCategoryIndex < Categories.Count
                ? Categories[SelectedCategoryIndex].Name
                : "未分类";

            var updatedPlan = new PlanItem
            {
                Id = PlanId,
                Title = Title,
                Content = Content,
                Priority = PriorityIndex + 1,
                Category = selectedCategory,
                IsCompleted = _originalPlan?.IsCompleted ?? false,
                AiFeedback = _originalPlan?.AiFeedback ?? string.Empty,
                CreatedAt = _originalPlan?.CreatedAt ?? DateTimeOffset.UtcNow.ToString("O"),
                DueDate = HasDueDate ? DueDate?.ToString("O") : null,
                ReminderEnabled = ReminderEnabled,
                ReminderTime = ReminderEnabled ? ReminderTime.ToString() : null
            };

            var success = await _apiService.UpdatePlanAsync(PlanId, updatedPlan);
            if (success)
            {
                await Shell.Current.DisplayAlert("成功", "计划已保存", "确定");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("错误", "保存失败", "确定");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}
