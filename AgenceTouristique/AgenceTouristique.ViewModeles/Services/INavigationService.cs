namespace AgenceTouristique.ViewModeles.Services;

/// <summary>Abstraction de la navigation Shell (GoToAsync) pour que les ViewModels ne connaissent pas les pages.</summary>
public interface INavigationService
{
    Task AllerAsync(string route, IDictionary<string, object>? parametres = null);
    Task RetourAsync();
}
