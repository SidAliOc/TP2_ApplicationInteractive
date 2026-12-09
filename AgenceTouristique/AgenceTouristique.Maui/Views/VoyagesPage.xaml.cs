using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

/// <summary>
/// Code-behind de la page des voyages. La logique se trouve dans le ViewModel (patron MVVM).
/// </summary>
public partial class VoyagesPage : ContentPage
{
    /// <summary>
    /// Reçoit le ViewModel par injection et le définit comme source des liaisons (BindingContext).
    /// </summary>
    public VoyagesPage(VoyagesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Déclenche seulement la commande : aucune logique dans le code-behind.
    /// <summary>
    /// Appelée à chaque affichage de la page : recharge les données.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is VoyagesViewModel vm)
            vm.ChargerCommand.Execute(null);
    }
}
