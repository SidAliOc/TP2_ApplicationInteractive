using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

/// <summary>
/// Contrat d'accès aux voyages.
/// </summary>
public interface IVoyageService
{
    /// <summary>
    /// Charge tous les voyages.
    /// </summary>
    Task<List<Voyage>> ChargerAsync();
    /// <summary>
    /// Enregistre la liste complète des voyages (dont les places disponibles).
    /// </summary>
    Task EnregistrerAsync(IEnumerable<Voyage> voyages);
    /// <summary>
    /// Cherche un voyage par son identifiant. Retourne null s'il n'existe pas.
    /// </summary>
    Task<Voyage?> ObtenirParIdAsync(string id);
}
