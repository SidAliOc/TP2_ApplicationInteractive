using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

// Shell remplit VoyageId avec le paramètre « voyageId » de GoToAsync.
/// <summary>
/// Code-behind de la page de détail d'un voyage. La logique se trouve dans le ViewModel (patron MVVM).
/// </summary>
[QueryProperty(nameof(VoyageId), VoyagesViewModel.ParametreVoyageId)]
public partial class DetailVoyagePage : ContentPage
{
    private readonly DetailVoyageViewModel _viewModel;

    /// <summary>
    /// Reçoit le ViewModel par injection et le définit comme source des liaisons (BindingContext).
    /// </summary>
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
