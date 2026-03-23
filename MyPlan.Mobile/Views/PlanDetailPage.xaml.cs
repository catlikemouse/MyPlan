using MyPlan.Mobile.Models;
using MyPlan.Mobile.ViewModels;

namespace MyPlan.Mobile.Views;

public partial class PlanDetailPage : ContentPage
{
    private readonly PlanDetailViewModel _viewModel;

    public PlanDetailPage(PlanItem plan)
    {
        InitializeComponent();
        _viewModel = new PlanDetailViewModel();
        BindingContext = _viewModel;
        Loaded += async (_, _) => await _viewModel.LoadAsync(plan);
    }
}
