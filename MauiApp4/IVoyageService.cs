
namespace GestionVoyages.Modeles;

public interface IVoyageService
{
    Task<List<Voyage>> ChargerAsync();

    Task EnregistrerAsync(IEnumerable<Voyage> voyages);
}
