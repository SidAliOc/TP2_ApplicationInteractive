using AgenceTouristique.Maui.Views;

namespace AgenceTouristique.Maui;

/// <summary>
/// Structure de navigation de l'application.
/// </summary>
public partial class AppShell : Shell
{
    /// <summary>
    /// Initialise le Shell et enregistre les routes des pages ouvertes par GoToAsync.
    /// </summary>
    public AppShell()
    {
        InitializeComponent();

        // Pages ouvertes par GoToAsync (hors hiérarchie du Shell)
        Routing.RegisterRoute("InscriptionPage", typeof(InscriptionPage));
        Routing.RegisterRoute("DetailVoyagePage", typeof(DetailVoyagePage));
    }
}
