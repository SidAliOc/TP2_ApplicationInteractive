using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Tests.Fakes;

/// <summary>
/// Faux service en mémoire : aucun fichier réel. Il peut simuler des erreurs et compter les enregistrements.
/// </summary>
public class FauxVoyageService : IVoyageService
{
    public List<Voyage> Liste { get; } = new();
    public int NbEnregistrements { get; private set; }
    public Exception? ErreurACharger { get; set; }

    /// <summary>
    /// Retourne une copie de la liste ou lance l'erreur simulée.
    /// </summary>
    public Task<List<Voyage>> ChargerAsync()
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(new List<Voyage>(Liste));
    }

    /// <summary>
    /// Remplace la liste en mémoire.
    /// </summary>
    public Task EnregistrerAsync(IEnumerable<Voyage> voyages)
    {
        NbEnregistrements++;
        Liste.Clear();
        Liste.AddRange(voyages);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Cherche par identifiant ou lance l'erreur simulée.
    /// </summary>
    public Task<Voyage?> ObtenirParIdAsync(string id)
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(Liste.FirstOrDefault(v => v.Id == id));
    }
}
