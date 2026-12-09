namespace AgenceTouristique.Modeles.Modeles;

/// <summary>
/// Représente une date de départ d'un voyage et le nombre de places encore libres.
/// Hérite d'ObjetObservable pour que l'écran se mette à jour automatiquement.
/// </summary>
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

    /// <summary>
    /// Indique si le départ est après la date reçue (comparaison des jours, sans l'heure).
    /// Un départ prévu aujourd'hui n'est donc plus considéré comme futur (RG03, RG09).
    /// </summary>
    public bool EstFutur(DateTime maintenant) => Date.Date > maintenant.Date;
}
