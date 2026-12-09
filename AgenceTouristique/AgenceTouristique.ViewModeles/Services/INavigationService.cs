namespace AgenceTouristique.ViewModeles.Services;

/// <summary>
/// Contrat de navigation entre les pages.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// Ouvre la page correspondant à la route, avec des paramètres facultatifs.
    /// </summary>
    Task AllerAsync(string route, IDictionary<string, object>? parametres = null);
    /// <summary>
    /// Revient à la page précédente.
    /// </summary>
    Task RetourAsync();
}
