using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Gère les utilisateurs dans le fichier XML, avec un cache en mémoire et un verrou contre les accès simultanés.
/// </summary>
public class UtilisateurXmlService : IUtilisateurService
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private List<Utilisateur>? _cache;

    /// <summary>
    /// Retourne une copie de la liste (les objets qu'elle contient restent partagés).
    /// </summary>
    public async Task<List<Utilisateur>> ChargerAsync()
    {
        await _verrou.WaitAsync();
        try
        {
            return new List<Utilisateur>(await ObtenirCacheAsync());
        }
        finally { _verrou.Release(); }
    }

    /// <summary>
    /// Écrit la liste dans le fichier XML, puis met à jour le cache.
    /// </summary>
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

    /// <summary>
    /// Cherche un utilisateur par courriel sans tenir compte de la casse.
    /// </summary>
    public async Task<Utilisateur?> ObtenirParCourrielAsync(string courriel)
    {
        List<Utilisateur> tous = await ChargerAsync();
        return tous.FirstOrDefault(u => string.Equals(u.Courriel, courriel?.Trim(),
            StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Lit le fichier au premier appel seulement, puis réutilise le cache.
    /// </summary>
    private async Task<List<Utilisateur>> ObtenirCacheAsync()
    {
        if (_cache is null)
            _cache = UtilisateurXml.Lire(await StockageXml.LireAsync(UtilisateurXml.NomFichier));
        return _cache;
    }
}
