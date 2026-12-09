using AgenceTouristique.ViewModeles;

namespace AgenceTouristique.Maui.Views;

/// <summary>
/// Code-behind de la page d'inscription. La logique se trouve dans le ViewModel (patron MVVM).
/// </summary>
public partial class InscriptionPage : ContentPage
{
    /// <summary>
    /// Reçoit le ViewModel par injection et le définit comme source des liaisons (BindingContext).
    /// </summary>
    public InscriptionPage(InscriptionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
