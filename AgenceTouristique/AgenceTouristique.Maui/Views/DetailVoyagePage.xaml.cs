using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

// Shell remplit VoyageId avec le paramètre « voyageId » de GoToAsync.
[QueryProperty(nameof(VoyageId), VoyagesViewModel.ParametreVoyageId)]
public partial class DetailVoyagePage : ContentPage
{
    private readonly DetailVoyageViewModel _viewModel;

    public DetailVoyagePage(DetailVoyageViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    // Transmet seulement l'identifiant au ViewModel et déclenche sa commande : aucune logique ici.
    public string VoyageId
    {
        set
        {
            _viewModel.VoyageId = value;
            _viewModel.ChargerCommand.Execute(null);
        }
    }
}
