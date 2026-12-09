using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

/// <summary>
/// Code-behind de la page des réservations. La logique se trouve dans le ViewModel (patron MVVM).
/// </summary>
public partial class ReservationsPage : ContentPage
{
    /// <summary>
    /// Reçoit le ViewModel par injection et le définit comme source des liaisons (BindingContext).
    /// </summary>
    public ReservationsPage(ReservationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Déclenche seulement la commande : aucune logique dans le code-behind.
    // Rechargé à chaque affichage : une réservation faite entre-temps apparaît sans recréer la page.
    /// <summary>
    /// Appelée à chaque affichage de la page : recharge les données.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ReservationsViewModel vm)
            vm.ChargerCommand.Execute(null);
    }
}
