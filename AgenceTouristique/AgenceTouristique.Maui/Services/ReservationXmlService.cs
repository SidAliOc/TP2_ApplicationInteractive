using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

public class ReservationXmlService : IReservationService
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private List<Reservation>? _cache;

    public async Task<List<Reservation>> ChargerAsync()
    {
        await _verrou.WaitAsync();
        try
        {
            return new List<Reservation>(await ObtenirCacheAsync());
        }
        finally { _verrou.Release(); }
    }

    public async Task EnregistrerAsync(IEnumerable<Reservation> reservations)
    {
        await _verrou.WaitAsync();
        try
        {
            List<Reservation> liste = reservations.ToList();
            await StockageXml.EcrireAsync(ReservationXml.NomFichier, ReservationXml.Ecrire(liste));
            _cache = liste;
        }
        finally { _verrou.Release(); }
    }

    public async Task<List<Reservation>> ObtenirParUtilisateurAsync(string utilisateurId)
    {
        List<Reservation> toutes = await ChargerAsync();
        return toutes.Where(r => r.UtilisateurId == utilisateurId).ToList();
    }

    private async Task<List<Reservation>> ObtenirCacheAsync()
    {
        if (_cache is null)
            _cache = ReservationXml.Lire(await StockageXml.LireAsync(ReservationXml.NomFichier));
        return _cache;
    }
}
