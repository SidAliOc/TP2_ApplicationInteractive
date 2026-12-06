using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class ConnexionPage : ContentPage
{
    public ConnexionPage(ConnexionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
