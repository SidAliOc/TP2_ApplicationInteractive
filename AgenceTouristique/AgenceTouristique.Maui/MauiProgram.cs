using AgenceTouristique.Maui.Services;
using AgenceTouristique.Maui.Views;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.ViewModeles;
using AgenceTouristique.ViewModeles.Services;
using Microsoft.Extensions.Logging;

namespace AgenceTouristique.Maui;

/// <summary>
/// Configuration de l'application : polices, injection de dépendances et journalisation.
/// </summary>
public static class MauiProgram
{
    /// <summary>
    /// Enregistre les services (une seule instance), les ViewModels et les pages (nouvelle instance à chaque demande), puis construit l'application.
    /// </summary>
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services XML (singletons : un seul cache en mémoire par fichier)
        builder.Services.AddSingleton<IUtilisateurService, UtilisateurXmlService>();
        builder.Services.AddSingleton<IVoyageService, VoyageXmlService>();
        builder.Services.AddSingleton<IReservationService, ReservationXmlService>();

        // Services d'infrastructure injectés dans les ViewModels
        builder.Services.AddSingleton<ISessionService, SessionService>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<IDialogueService, DialogueService>();

        // ViewModels et pages
        builder.Services.AddTransient<ConnexionViewModel>();
        builder.Services.AddTransient<InscriptionViewModel>();
        builder.Services.AddTransient<VoyagesViewModel>();
        builder.Services.AddTransient<DetailVoyageViewModel>();
        builder.Services.AddTransient<ReservationsViewModel>();
        builder.Services.AddTransient<ConnexionPage>();
        builder.Services.AddTransient<InscriptionPage>();
        builder.Services.AddTransient<VoyagesPage>();
        builder.Services.AddTransient<DetailVoyagePage>();
        builder.Services.AddTransient<ReservationsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
