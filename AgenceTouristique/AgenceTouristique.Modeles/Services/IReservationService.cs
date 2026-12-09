using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

/// <summary>
/// Contrat d'accès aux réservations. Les ViewModels dépendent de cette interface, ce qui permet de la remplacer par un faux service dans les tests.
/// </summary>
public interface IReservationService
{
    /// <summary>
    /// Charge toutes les réservations.
    /// </summary>
    Task<List<Reservation>> ChargerAsync();
    /// <summary>
    /// Enregistre la liste complète des réservations (remplace l'ancienne).
    /// </summary>
    Task EnregistrerAsync(IEnumerable<Reservation> reservations);
    /// <summary>
    /// Retourne seulement les réservations de l'utilisateur indiqué.
    /// </summary>
    Task<List<Reservation>> ObtenirParUtilisateurAsync(string utilisateurId);
}
