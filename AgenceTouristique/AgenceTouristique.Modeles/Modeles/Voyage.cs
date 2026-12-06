namespace AgenceTouristique.Modeles.Modeles;

public class Voyage : ObjetObservable
{
    private string _id = string.Empty;
    private string _type = string.Empty;
    private string _destination = string.Empty;
    private string _resume = string.Empty;
    private string _description = string.Empty;
    private int _dureeJours;
    private decimal _prixParPersonne;
    private string _image = string.Empty;

    public string Id { get => _id; set => Modifier(ref _id, value); }
    public string Type { get => _type; set => Modifier(ref _type, value); }
    public string Destination { get => _destination; set => Modifier(ref _destination, value); }
    public string Resume { get => _resume; set => Modifier(ref _resume, value); }
    public string Description { get => _description; set => Modifier(ref _description, value); }
    public int DureeJours { get => _dureeJours; set => Modifier(ref _dureeJours, value); }

    public decimal PrixParPersonne
    {
        get => _prixParPersonne;
        set { if (Modifier(ref _prixParPersonne, value)) OnPropertyChanged(nameof(PrixAffiche)); }
    }

    /// <summary>Nom du fichier ou URL de l'image.</summary>
    public string Image { get => _image; set => Modifier(ref _image, value); }

    public List<DepartVoyage> Departs { get; set; } = new();

    public string PrixAffiche => $"{PrixParPersonne:0.00} $ / pers.";

    /// <summary>Le départ futur le plus proche, ou null s'il n'y en a aucun (page détail).</summary>
    public DepartVoyage? ProchainDepartFutur(DateTime maintenant)
        => Departs.Where(d => d.EstFutur(maintenant)).OrderBy(d => d.Date).FirstOrDefault();

    public bool ADepartLe(DateTime date)
        => Departs.Any(d => d.Date.Date == date.Date);
}
