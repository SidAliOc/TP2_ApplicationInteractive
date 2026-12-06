using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

public class UtilisateurXmlService : IUtilisateurService
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private List<Utilisateur>? _cache;

    public async Task<List<Utilisateur>> ChargerAsync()
    {
        await _verrou.WaitAsync();
        try
        {
            return new List<Utilisateur>(await ObtenirCacheAsync());
        }
        finally { _verrou.Release(); }
    }

    public async Task EnregistrerAsync(IEnumerable<Utilisateur> utilisateurs)
    {
        await _verrou.WaitAsync();
        try
        {
            List<Utilisateur> liste = utilisateurs.ToList();
            await StockageXml.EcrireAsync(UtilisateurXml.NomFichier, UtilisateurXml.Ecrire(liste));
            _cache = liste;
        }
        finally { _verrou.Release(); }
    }

    public async Task<Utilisateur?> ObtenirParCourrielAsync(string courriel)
    {
        List<Utilisateur> tous = await ChargerAsync();
        return tous.FirstOrDefault(u => string.Equals(u.Courriel, courriel?.Trim(),
            StringComparison.OrdinalIgnoreCase));
    }

    private async Task<List<Utilisateur>> ObtenirCacheAsync()
    {
        if (_cache is null)
            _cache = UtilisateurXml.Lire(await StockageXml.LireAsync(UtilisateurXml.NomFichier));
        return _cache;
    }
}
