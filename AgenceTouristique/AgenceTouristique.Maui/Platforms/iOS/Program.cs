using ObjCRuntime;
using UIKit;

namespace AgenceTouristique.Maui
{
    /// <summary>
    /// Contient le point d'entrée iOS / Mac.
    /// </summary>
    public class Program
    {
        // This is the main entry point of the application.
        /// <summary>
        /// Point d'entrée : lance l'application avec AppDelegate.
        /// </summary>
        static void Main(string[] args)
        {
            // if you want to use a different Application Delegate class from "AppDelegate"
            // you can specify it here.
            UIApplication.Main(args, null, typeof(AppDelegate));
        }
    }
}
