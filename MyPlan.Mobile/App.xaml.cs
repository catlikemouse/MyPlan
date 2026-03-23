using MyPlan.Mobile.Views;

namespace MyPlan.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var tabbedPage = new TabbedPage
        {
            Children =
            {
                new NavigationPage(new MainPage()) { Title = "计划", IconImageSource = "plan_icon.png" },
                new NavigationPage(new StatisticsPage()) { Title = "统计", IconImageSource = "stats_icon.png" }
            }
        };
        return new Window(tabbedPage);
    }
}
