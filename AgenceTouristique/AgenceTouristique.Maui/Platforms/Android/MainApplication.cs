using Android.App;
using Android.Runtime;

namespace AgenceTouristique.Maui
{
    /// <summary>
    /// Classe d'application Android qui démarre MAUI.
    /// </summary>
    [Application]
    public class MainApplication : MauiApplication
    {
        /// <summary>
        /// Constructeur requis par Android pour relier l'objet natif à l'objet C#.
        /// </summary>
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        /// <summary>
        /// Construit l'application MAUI à partir de MauiProgram.
        /// </summary>
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
