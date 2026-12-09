namespace AgenceTouristique.Maui;

/// <summary>
/// Point de départ de l'application MAUI.
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// Initialise les ressources définies dans App.xaml.
    /// </summary>
    public App()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Crée la fenêtre principale contenant le Shell.
    /// </summary>
    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new AppShell());
}
