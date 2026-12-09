using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Conserve en mémoire l'utilisateur connecté.
/// </summary>
public class SessionService : ISessionService
{
    public Utilisateur? UtilisateurCourant { get; set; }
    public bool EstConnecte => UtilisateurCourant is not null;
    /// <summary>
    /// Vide la session.
    /// </summary>
    public void Deconnecter() => UtilisateurCourant = null;
}
