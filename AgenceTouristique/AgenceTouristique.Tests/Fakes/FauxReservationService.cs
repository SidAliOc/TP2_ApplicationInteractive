using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;

namespace AgenceTouristique.Tests.Fakes;

/// <summary>Faux service en mémoire : aucun fichier réel, aucun MAUI.</summary>
public class FauxReservationService : IReservationService
{
    public List<Reservation> Liste { get; } = new();
    public int NbEnregistrements { get; private set; }
    public Exception? ErreurACharger { get; set; }
    public Exception? ErreurAEnregistrer { get; set; }

    public Task<List<Reservation>> ChargerAsync()
    {
        if (ErreurACharger is not null) throw ErreurACharger;
        return Task.FromResult(new List<Reservation>(Liste));
    }

    public Task EnregistrerAsync(IEnumerable<Reservation> reservations)
    {
        if (ErreurAEnregistrer is not null) throw ErreurAEnregistrer;
        NbEnregistrements++;
        Liste.Clear();
        Liste.AddRange(reservations);
        return Task.CompletedTask;
    }

    public Task<List<Reservation>> ObtenirParUtilisateurAsync(string utilisateurId)
        => Task.FromResult(Liste.Where(r => r.UtilisateurId == utilisateurId).ToList());
}
