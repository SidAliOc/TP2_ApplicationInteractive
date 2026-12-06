using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

public interface IReservationService
{
    Task<List<Reservation>> ChargerAsync();
    Task EnregistrerAsync(IEnumerable<Reservation> reservations);
    Task<List<Reservation>> ObtenirParUtilisateurAsync(string utilisateurId);
}
