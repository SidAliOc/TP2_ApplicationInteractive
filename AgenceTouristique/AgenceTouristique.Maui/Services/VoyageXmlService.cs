using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Gère les voyages dans le fichier XML, avec un cache en mémoire et un verrou contre les accès simultanés.
/// </summary>
public class VoyageXmlService : IVoyageService
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private List<Voyage>? _cache;

    /// <summary>
    /// Retourne une copie de la liste (les objets qu'elle contient restent partagés).
    /// </summary>
    public async Task<List<Voyage>> ChargerAsync()
    {
        await _verrou.WaitAsync();
        try
        {
            return new List<Voyage>(await ObtenirCacheAsync());
        }
        finally { _verrou.Release(); }
    }

    /// <summary>
    /// Écrit la liste dans le fichier XML, puis met à jour le cache.
    /// </summary>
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

    /// <summary>
    /// Cherche un voyage par identifiant.
    /// </summary>
    public async Task<Voyage?> ObtenirParIdAsync(string id)
    {
        List<Voyage> tous = await ChargerAsync();
        return tous.FirstOrDefault(v => v.Id == id);
    }

    /// <summary>
    /// Lit le fichier au premier appel seulement, puis réutilise le cache.
    /// </summary>
    private async Task<List<Voyage>> ObtenirCacheAsync()
    {
        if (_cache is null)
            _cache = VoyageXml.Lire(await StockageXml.LireAsync(VoyageXml.NomFichier));
        return _cache;
    }
}
