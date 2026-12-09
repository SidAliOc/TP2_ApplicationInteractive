using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Version MAUI de la navigation, basée sur Shell.
/// </summary>
public class NavigationService : INavigationService
{
    /// <summary>
    /// Navigue vers la route, avec les paramètres s'il y en a.
    /// </summary>
    public Task AllerAsync(string route, IDictionary<string, object>? parametres = null)
        => parametres is null
            ? Shell.Current.GoToAsync(route)
            : Shell.Current.GoToAsync(route, parametres);

    /// <summary>
    /// Remonte d'un niveau dans la navigation.
    /// </summary>
    public Task RetourAsync() => Shell.Current.GoToAsync("..");
}
