using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class VoyagesPage : ContentPage
{
    public VoyagesPage(VoyagesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Déclenche seulement la commande : aucune logique dans le code-behind.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is VoyagesViewModel vm)
            vm.ChargerCommand.Execute(null);
    }
}
