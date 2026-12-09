using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

/// <summary>
/// Code-behind de la page de connexion. La logique se trouve dans le ViewModel (patron MVVM).
/// </summary>
public partial class ConnexionPage : ContentPage
{
    /// <summary>
    /// Reçoit le ViewModel par injection et le définit comme source des liaisons (BindingContext).
    /// </summary>
    public ConnexionPage(ConnexionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
