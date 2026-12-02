using GestionVoyages.Maui.Services;
using GestionVoyages.Modeles;
using GestionVoyages.ViewModels;
using Microsoft.Extensions.Logging;

namespace MauiApp4
{
    public static class MauiProgram
    {
            public static MauiApp CreateMauiApp()
            {
                MauiAppBuilder builder = MauiApp.CreateBuilder();
                builder.UseMauiApp<App>();
                builder.Services.AddSingleton<IVoyageService,
                VoyageXmlService>();
                builder.Services.AddTransient<VoyagesViewModel>();
                builder.Services.AddTransient<View>();
                return builder.Build();
            }
        }
    }
