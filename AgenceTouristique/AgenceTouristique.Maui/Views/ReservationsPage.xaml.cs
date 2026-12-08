using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class ReservationsPage : ContentPage
{
    public ReservationsPage(ReservationsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Déclenche seulement la commande : aucune logique dans le code-behind.
    // Rechargé à chaque affichage : une réservation faite entre-temps apparaît sans recréer la page.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ReservationsViewModel vm)
            vm.ChargerCommand.Execute(null);
    }
}
