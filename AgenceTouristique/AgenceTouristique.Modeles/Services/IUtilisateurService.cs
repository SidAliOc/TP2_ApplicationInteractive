using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

public interface IUtilisateurService
{
    Task<List<Utilisateur>> ChargerAsync();
    Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs);
    Task<Utilisateur?> ObtenirParCourrielAsync(string courriel);
}
