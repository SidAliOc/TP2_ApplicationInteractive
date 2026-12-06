using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Maui.Services;

public class NavigationService : INavigationService
{
    public Task AllerAsync(string route, IDictionary<string, object>? parametres = null)
        => parametres is null
            ? Shell.Current.GoToAsync(route)
            : Shell.Current.GoToAsync(route, parametres);

    public Task RetourAsync() => Shell.Current.GoToAsync("..");
}
