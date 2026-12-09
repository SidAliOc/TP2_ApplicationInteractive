using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Tests.Fakes;

/// <summary>
/// Faux service en mémoire : aucun fichier réel. Il peut simuler des erreurs et compter les enregistrements.
/// </summary>
public class FauxUtilisateurService : IUtilisateurService
{
    public List<Utilisateur> Liste { get; } = new();
    public int NbEnregistrements { get; private set; }
    public Exception? ErreurACharger { get; set; }

    /// <summary>
    /// Retourne une copie de la liste ou lance l'erreur simulée.
    /// </summary>
    public Task<List<Utilisateur>> ChargerAsync()
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(new List<Utilisateur>(Liste));
    }

    /// <summary>
    /// Remplace la liste en mémoire.
    /// </summary>
    public Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs)
    {
        NbEnregistrements++;
        Liste.Clear();
        Liste.AddRange(utilisateurs);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Cherche par courriel ou lance l'erreur simulée.
    /// </summary>
    public Task<Utilisateur?> ObtenirParCourrielAsync(string courriel)
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(Liste.FirstOrDefault(u =>
            string.Equals(u.Courriel, courriel, StringComparison.OrdinalIgnoreCase)));
    }
}
