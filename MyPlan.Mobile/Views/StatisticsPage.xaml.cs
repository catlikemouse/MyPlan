using MyPlan.Mobile.ViewModels;

namespace MyPlan.Mobile.Views;

public partial class StatisticsPage : ContentPage
{
    private readonly StatisticsViewModel _viewModel;

    public StatisticsPage()
    {
        InitializeComponent();
        _viewModel = (StatisticsViewModel)BindingContext;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadStatisticsCommand.ExecuteAsync(null);
    }
}
