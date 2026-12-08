using AgenceTouristique.Maui.Views;

namespace AgenceTouristique.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pages ouvertes par GoToAsync (hors hiérarchie du Shell)
        Routing.RegisterRoute("InscriptionPage", typeof(InscriptionPage));
        Routing.RegisterRoute("DetailVoyagePage", typeof(DetailVoyagePage));
    }
}
