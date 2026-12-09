using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.ViewModeles.Services;

/// <summary>
/// Mémorise l'utilisateur connecté pendant l'utilisation de l'application (RG03).
/// </summary>
public interface ISessionService
{
    Utilisateur? UtilisateurCourant { get; set; }
    bool EstConnecte { get; }
    /// <summary>
    /// Oublie l'utilisateur connecté.
    /// </summary>
    void Deconnecter();
}
