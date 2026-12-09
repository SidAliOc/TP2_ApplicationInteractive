using Foundation;

namespace AgenceTouristique.Maui
{
    /// <summary>
    /// Délégué iOS / Mac qui gère le démarrage de l'application.
    /// </summary>
    [Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        /// <summary>
        /// Construit l'application MAUI à partir de MauiProgram.
        /// </summary>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
