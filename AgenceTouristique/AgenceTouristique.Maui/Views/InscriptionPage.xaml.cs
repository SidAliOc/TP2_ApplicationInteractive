using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

public partial class InscriptionPage : ContentPage
{
    public InscriptionPage(InscriptionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
