using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Le service garde la liste en mémoire (singleton) : ObtenirParIdAsync renvoie donc la même
/// instance de Voyage que ChargerAsync, et une réservation modifie un objet partagé.
/// </summary>
public class VoyageXmlService : IVoyageService
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private List<Voyage>? _cache;

    public async Task<List<Voyage>> ChargerAsync()
    {
        await _verrou.WaitAsync();
        try
        {
            return new List<Voyage>(await ObtenirCacheAsync());
        }
        finally { _verrou.Release(); }
    }

    public async Task EnregistrerAsync(IEnumerable<Voyage> voyages)
    {
        await _verrou.WaitAsync();
        try
        {
            List<Voyage> liste = voyages.ToList();
            await StockageXml.EcrireAsync(VoyageXml.NomFichier, VoyageXml.Ecrire(liste));
            _cache = liste;
        }
        finally { _verrou.Release(); }
    }

    public async Task<Voyage?> ObtenirParIdAsync(string id)
    {
        List<Voyage> tous = await ChargerAsync();
        return tous.FirstOrDefault(v => v.Id == id);
    }

    private async Task<List<Voyage>> ObtenirCacheAsync()
    {
        if (_cache is null)
            _cache = VoyageXml.Lire(await StockageXml.LireAsync(VoyageXml.NomFichier));
        return _cache;
    }
}
