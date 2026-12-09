using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace AgenceTouristique.Maui.WinUI
{
    /// <summary>
    /// Point de départ de l'application MAUI.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initialise les ressources définies dans App.xaml.
        /// </summary>
        public App()
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Construit l'application MAUI en appelant la configuration commune de MauiProgram.
        /// </summary>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}
