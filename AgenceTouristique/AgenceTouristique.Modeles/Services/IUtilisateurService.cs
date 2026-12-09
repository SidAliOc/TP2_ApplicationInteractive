using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

/// <summary>
/// Contrat d'accès aux comptes utilisateurs.
/// </summary>
public interface IUtilisateurService
{
    /// <summary>
    /// Charge tous les utilisateurs.
    /// </summary>
    Task<List<Utilisateur>> ChargerAsync();
    /// <summary>
    /// Enregistre la liste complète des utilisateurs.
    /// </summary>
    Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs);
    /// <summary>
    /// Cherche un utilisateur par son courriel. Retourne null s'il n'existe pas.
    /// </summary>
    Task<Utilisateur?> ObtenirParCourrielAsync(string courriel);
}
