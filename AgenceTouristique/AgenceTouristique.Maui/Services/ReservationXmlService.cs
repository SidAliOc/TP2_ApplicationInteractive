using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Gère les réservations dans le fichier XML, avec un cache en mémoire et un verrou contre les accès simultanés.
/// </summary>
public class ReservationXmlService : IReservationService
{
    private readonly SemaphoreSlim _verrou = new(1, 1);
    private List<Reservation>? _cache;

    /// <summary>
    /// Retourne une copie de la liste (les objets qu'elle contient restent partagés).
    /// </summary>
    public async Task<List<Reservation>> ChargerAsync()
    {
        await _verrou.WaitAsync();
        try
        {
            return new List<Reservation>(await ObtenirCacheAsync());
        }
        finally { _verrou.Release(); }
    }

    /// <summary>
    /// Écrit la liste dans le fichier XML, puis met à jour le cache.
    /// </summary>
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

    /// <summary>
    /// Retourne les réservations d'un seul utilisateur.
    /// </summary>
    public async Task<List<Reservation>> ObtenirParUtilisateurAsync(string utilisateurId)
    {
        List<Reservation> toutes = await ChargerAsync();
        return toutes.Where(r => r.UtilisateurId == utilisateurId).ToList();
    }

    /// <summary>
    /// Lit le fichier au premier appel seulement, puis réutilise le cache.
    /// </summary>
    private async Task<List<Reservation>> ObtenirCacheAsync()
    {
        if (_cache is null)
            _cache = ReservationXml.Lire(await StockageXml.LireAsync(ReservationXml.NomFichier));
        return _cache;
    }
}
