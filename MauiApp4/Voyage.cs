using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace GestionVoyages.Modeles;

public class Voyage : INotifyPropertyChanged
{
    private int _id;
    private string _destination = string.Empty;
    private decimal _prix;
    private int _nombrePlaces;
    public int Id
    {
        get => _id;
        set
        {
            if (_id == value) return;
            _id = value;
            OnPropertyChanged();
        }
    }
    public string Destination
    {
        get => _destination;
        set
        {
            if (_destination == value) return;
            _destination = value;
            OnPropertyChanged();
        }
    }
    public decimal Prix
    {
        get => _prix;
        set
        {
            if (_prix == value) return;
            _prix = value;
            OnPropertyChanged();
            // On met aussi à jour RevenuPotentiel => Prix * NombrePlaces;
            // qui est calculé avec Prix et NombrePlaces
            OnPropertyChanged(nameof(RevenuPotentiel));
        }
    }
    public int NombrePlaces
    {
        get => _nombrePlaces;
        set
        {
            if (_nombrePlaces == value) return;
            _nombrePlaces = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(RevenuPotentiel));
        }
    }
    public decimal RevenuPotentiel => Prix * NombrePlaces;
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));
    }
}