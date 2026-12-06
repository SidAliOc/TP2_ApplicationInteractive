using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Tests.Fakes;

/// <summary>Faux service en mémoire : aucun fichier réel, aucun MAUI.</summary>
public class FauxUtilisateurService : IUtilisateurService
{
    public List<Utilisateur> Liste { get; } = new();
    public int NbEnregistrements { get; private set; }
    public Exception? ErreurACharger { get; set; }

    public Task<List<Utilisateur>> ChargerAsync()
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(new List<Utilisateur>(Liste));
    }

    public Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs)
    {
        NbEnregistrements++;
        Liste.Clear();
        Liste.AddRange(utilisateurs);
        return Task.CompletedTask;
    }

    public Task<Utilisateur?> ObtenirParCourrielAsync(string courriel)
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(Liste.FirstOrDefault(u =>
            string.Equals(u.Courriel, courriel, StringComparison.OrdinalIgnoreCase)));
    }
}
