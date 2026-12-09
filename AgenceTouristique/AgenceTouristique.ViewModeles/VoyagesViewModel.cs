using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Logique de la liste des voyages : chargement, filtres de recherche et ouverture du détail.
/// </summary>
public class VoyagesViewModel : BaseViewModel
{
    public const string ToutesCategories = "Tous";
    public const string RouteDetailVoyage = "DetailVoyagePage";
    public const string ParametreVoyageId = "voyageId";

    private readonly IVoyageService _voyages;
    private readonly INavigationService _navigation;

    // Liste source chargée par le service : jamais modifiée par les filtres.
    private List<Voyage> _tous = new();

    private string _destination = string.Empty;
    private string _typeSelectionne = ToutesCategories;
    private string _budgetMaximal = string.Empty;
    private bool _filtrerParDate;
    private DateTime _dateDepart = DateTime.Today;
    private Voyage? _voyageSelectionne;

    /// <summary>
    /// Reçoit les services et crée les quatre commandes de la page.
    /// </summary>
    public VoyagesViewModel(IVoyageService voyages, INavigationService navigation)
    {
        _voyages = voyages;
        _navigation = navigation;

        ChargerCommand = new CommandeAsynchrone(ChargerAsync);
        RechercherCommand = new Commande(Rechercher);
        ReinitialiserCommand = new Commande(Reinitialiser);
        OuvrirDetailCommand = new CommandeAsynchrone(OuvrirDetailAsync);
    }

    // Listes exposées à la vue
    public ObservableCollection<Voyage> Voyages { get; } = new();
    public ObservableCollection<string> TypesDisponibles { get; } = new() { ToutesCategories };

    // Critères de recherche
    public string Destination { get => _destination; set => ModifierPropriete(ref _destination, value); }

    public string TypeSelectionne
    {
        get => _typeSelectionne;
        set => ModifierPropriete(ref _typeSelectionne, value ?? ToutesCategories);
    }

    /// <summary>Texte saisi (vide = pas de limite). Converti avec InvariantCulture au moment de la recherche.</summary>
    public string BudgetMaximal { get => _budgetMaximal; set => ModifierPropriete(ref _budgetMaximal, value); }

    public bool FiltrerParDate { get => _filtrerParDate; set => ModifierPropriete(ref _filtrerParDate, value); }
    public DateTime DateDepart { get => _dateDepart; set => ModifierPropriete(ref _dateDepart, value.Date); }

    public Voyage? VoyageSelectionne
    {
        get => _voyageSelectionne;
        set => ModifierPropriete(ref _voyageSelectionne, value);
    }

    public string ResumeResultats => $"{Voyages.Count} voyage(s) sur {_tous.Count}";

    // Commandes
    public CommandeAsynchrone ChargerCommand { get; }
    public Commande RechercherCommand { get; }
    public Commande ReinitialiserCommand { get; }
    public CommandeAsynchrone OuvrirDetailCommand { get; }

    /// <summary>
    /// Charge les voyages, met à jour la liste des types et réapplique les filtres.
    /// </summary>
    private async Task ChargerAsync()
    {
        MessageErreur = string.Empty;
        try
        {
            EstOccupe = true;
            _tous = await _voyages.ChargerAsync();
            MettreAJourTypes();
            Rechercher();   // réapplique les critères courants sur la liste fraîchement chargée
        }
        catch (DonneesXmlException ex)
        {
            MessageErreur = ex.Message;   // RG10
        }
        finally
        {
            EstOccupe = false;
        }
    }

    /// <summary>
    /// Valide le budget puis applique les critères.
    /// </summary>
    private void Rechercher()
    {
        MessageErreur = string.Empty;
        if (!TryLireBudget(out decimal? budget)) return;
        Appliquer(budget);
    }

    /// <summary>
    /// Remet tous les critères à leur valeur par défaut et affiche tous les voyages.
    /// </summary>
    private void Reinitialiser()
    {
        Destination = string.Empty;
        TypeSelectionne = ToutesCategories;
        BudgetMaximal = string.Empty;
        FiltrerParDate = false;
        DateDepart = DateTime.Today;
        MessageErreur = string.Empty;
        Appliquer(null);
    }

    /// <summary>
    /// Navigue vers la page de détail en transmettant l'identifiant du voyage choisi.
    /// </summary>
    private async Task OuvrirDetailAsync(object? parametre)
    {
        if (parametre is not Voyage voyage) return;   // ex. : désélection déclenchée par la vue

        try
        {
            await _navigation.AllerAsync(RouteDetailVoyage,
                new Dictionary<string, object> { [ParametreVoyageId] = voyage.Id });
        }
        catch (Exception)
        {
            // Shell lève une exception si la route est inconnue ou si la navigation échoue.
            MessageErreur = "Impossible d'ouvrir le détail du voyage.";
        }
        finally
        {
            VoyageSelectionne = null;   // permet de resélectionner le même voyage au retour
        }
    }

    /// <summary>
    /// Filtre par destination, type, budget et date, puis remplit la collection affichée.
    /// </summary>
    private void Appliquer(decimal? budget)
    {
        IEnumerable<Voyage> resultat = _tous;

        string recherche = Normaliser(Destination.Trim());
        if (recherche.Length > 0)
            resultat = resultat.Where(v => Normaliser(v.Destination).Contains(recherche));

        if (!string.IsNullOrEmpty(TypeSelectionne) && TypeSelectionne != ToutesCategories)
            resultat = resultat.Where(v => string.Equals(v.Type, TypeSelectionne, StringComparison.OrdinalIgnoreCase));

        if (budget.HasValue)
            resultat = resultat.Where(v => v.PrixParPersonne <= budget.Value);

        if (FiltrerParDate)
            resultat = resultat.Where(v => v.ADepartLe(DateDepart));

        List<Voyage> filtres = resultat.ToList();
        Voyages.Clear();
        foreach (Voyage v in filtres) Voyages.Add(v);
        OnPropertyChanged(nameof(ResumeResultats));
    }

    /// <summary>
    /// Convertit le budget saisi. Un champ vide signifie aucune limite ; une valeur invalide affiche une erreur.
    /// </summary>
    private bool TryLireBudget(out decimal? budget)
    {
        budget = null;
        string texte = BudgetMaximal?.Trim() ?? string.Empty;
        if (texte.Length == 0) return true;

        // Accepte « 250,50 » comme « 250.50 ».
        if (decimal.TryParse(texte.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal valeur)
            && valeur >= 0)
        {
            budget = valeur;
            return true;
        }

        MessageErreur = "Le budget maximal doit être un nombre positif.";
        return false;
    }

    /// <summary>
    /// Reconstruit la liste des types sans doublons et conserve le choix actuel si possible.
    /// </summary>
    private void MettreAJourTypes()
    {
        string courant = TypeSelectionne;
        List<string> types = _tous
            .Select(v => v.Type)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(t => t, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        TypesDisponibles.Clear();
        TypesDisponibles.Add(ToutesCategories);
        foreach (string t in types) TypesDisponibles.Add(t);

        TypeSelectionne = TypesDisponibles.Contains(courant) ? courant : ToutesCategories;
    }

    /// <summary>
    /// Met le texte en minuscules sans accents pour faciliter la comparaison.
    /// </summary>
    internal static string Normaliser(string texte)
    {
        StringBuilder sb = new();
        foreach (char c in texte.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }
}
