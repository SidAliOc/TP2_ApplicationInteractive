using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.ViewModeles.Services;

/// <summary>Mémorise l'utilisateur connecté (RG03).</summary>
public interface ISessionService
{
    Utilisateur? UtilisateurCourant { get; set; }
    bool EstConnecte { get; }
    void Deconnecter();
}
