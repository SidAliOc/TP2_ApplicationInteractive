namespace AgenceTouristique.Modeles.Modeles;

public class DepartVoyage : ObjetObservable
{
    private DateTime _date;
    private int _placesDisponibles;

    public DateTime Date
    {
        get => _date;
        set { if (Modifier(ref _date, value.Date)) OnPropertyChanged(nameof(Libelle)); }
    }

    public int PlacesDisponibles
    {
        get => _placesDisponibles;
        set
        {
            if (Modifier(ref _placesDisponibles, value))
            {
                OnPropertyChanged(nameof(Libelle));
                OnPropertyChanged(nameof(EstComplet));
            }
        }
    }

    public bool EstComplet => PlacesDisponibles <= 0;

    /// <summary>Texte affiché dans le Picker.</summary>
    public string Libelle => $"{Date:yyyy-MM-dd} ({PlacesDisponibles} places)";

    /// <summary>Un départ est futur si sa date est strictement après aujourd'hui (RG03, RG09).</summary>
    public bool EstFutur(DateTime maintenant) => Date.Date > maintenant.Date;
}
