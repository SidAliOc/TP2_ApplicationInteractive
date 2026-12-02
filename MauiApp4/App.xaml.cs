namespace MauiApp4;

public partial class App : Application
{
    public App(View view)
    {
        InitializeComponent();
        MainPage = new NavigationPage(view);
    }
}