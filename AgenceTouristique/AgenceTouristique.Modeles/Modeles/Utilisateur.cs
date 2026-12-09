namespace AgenceTouristique.Modeles.Modeles;

/// <summary>
/// Compte d'un client de l'agence : identité, coordonnées et mot de passe (conservé en texte clair dans le XML).
/// </summary>
public class Utilisateur : ObjetObservable
{
    private string _id = string.Empty;
    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _courriel = string.Empty;
    private int _age;
    private string _telephone = string.Empty;
    private string _adresse = string.Empty;
    private string _motDePasse = string.Empty;

    public string Id { get => _id; set => Modifier(ref _id, value); }

    public string Nom
    {
        get => _nom;
        set { if (Modifier(ref _nom, value)) OnPropertyChanged(nameof(NomComplet)); }
    }

    public string Prenom
    {
        get => _prenom;
        set { if (Modifier(ref _prenom, value)) OnPropertyChanged(nameof(NomComplet)); }
    }

    public string Courriel { get => _courriel; set => Modifier(ref _courriel, value); }
    public int Age { get => _age; set => Modifier(ref _age, value); }
    public string Telephone { get => _telephone; set => Modifier(ref _telephone, value); }
    public string Adresse { get => _adresse; set => Modifier(ref _adresse, value); }
    public string MotDePasse { get => _motDePasse; set => Modifier(ref _motDePasse, value); }

    public string NomComplet => $"{Prenom} {Nom}".Trim();
}
