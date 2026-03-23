using MyPlan.Mobile.ViewModels;

namespace MyPlan.Mobile.Views;

public partial class MainPage : ContentPage
{
    private readonly MainViewModel _viewModel;

    public MainPage()
    {
        InitializeComponent();
        _viewModel = (MainViewModel)BindingContext;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadPlansCommand.ExecuteAsync(null);
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        // Auto-search when text is cleared
        if (string.IsNullOrEmpty(e.NewTextValue))
        {
            _viewModel.ApplyFilterCommand.ExecuteAsync(null);
        }
    }
}
