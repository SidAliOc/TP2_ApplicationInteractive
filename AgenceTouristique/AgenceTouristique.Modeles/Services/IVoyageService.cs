using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Services;

public interface IVoyageService
{
    Task<List<Voyage>> ChargerAsync();
    Task EnregistrerAsync(IEnumerable<Voyage> voyages);
    Task<Voyage?> ObtenirParIdAsync(string id);
}
