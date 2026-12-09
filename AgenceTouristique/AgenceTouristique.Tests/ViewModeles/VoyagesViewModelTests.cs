using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.Tests.Fakes;
using AgenceTouristique.ViewModeles;
using NUnit.Framework;

namespace AgenceTouristique.Tests.ViewModeles;

/// <summary>
/// Tests unitaires (VoyagesViewModelTests). Chaque test suit le modèle : préparer, agir, vérifier.
/// </summary>
[TestFixture]
public class VoyagesViewModelTests
{
    private FauxVoyageService _service = null!;
    private FausseNavigation _navigation = null!;
    private VoyagesViewModel _vm = null!;

    /// <summary>
    /// Exécutée avant chaque test : crée de nouveaux faux services, les données et le ViewModel, pour que les tests restent indépendants.
    /// </summary>
    [SetUp]
    public async Task Initialiser()
    {
        _service = new FauxVoyageService();
        _service.Liste.Add(CreerVoyage("V001", "Culturel", "Montréal, Québec", 150m, new DateTime(2027, 3, 15)));
        _service.Liste.Add(CreerVoyage("V002", "Culturel", "Québec, Québec", 250m, new DateTime(2027, 5, 10)));
        _service.Liste.Add(CreerVoyage("V003", "Aventure", "Gaspésie, Québec", 500m, new DateTime(2027, 7, 10)));
        _service.Liste.Add(CreerVoyage("V004", "Bien-être", "Vancouver, Colombie-Britannique", 899.99m,
            new DateTime(2027, 7, 10), new DateTime(2027, 9, 1)));

        _navigation = new FausseNavigation();
        _vm = new VoyagesViewModel(_service, _navigation);
        await _vm.ChargerCommand.ExecuterAsync();
    }

    /// <summary>
    /// Méthode d'aide : construit un objet de test.
    /// </summary>
    private static Voyage CreerVoyage(string id, string type, string destination, decimal prix, params DateTime[] departs)
    {
        Voyage v = new() { Id = id, Type = type, Destination = destination, PrixParPersonne = prix };
        foreach (DateTime d in departs)
            v.Departs.Add(new DepartVoyage { Date = d, PlacesDisponibles = 10 });
        return v;
    }

    /// <summary>
    /// Test : charger ; affiche tous les voyages et les types.
    /// </summary>
    [Test]
    public void Charger_AfficheTousLesVoyagesEtLesTypes()
    {
        Assert.That(_vm.Voyages, Has.Count.EqualTo(4));
        Assert.That(_vm.TypesDisponibles, Is.EqualTo(new[] { "Tous", "Aventure", "Bien-être", "Culturel" }));
        Assert.That(_vm.TypeSelectionne, Is.EqualTo(VoyagesViewModel.ToutesCategories));
    }

    /// <summary>
    /// Test : charger ; erreur de lecture xml ; affiche un message sans planter.
    /// </summary>
    [Test]
    public async Task Charger_ErreurDeLectureXml_AfficheUnMessageSansPlanter()
    {
        _service.ErreurACharger = new DonneesXmlException("Le fichier voyages.xml est mal formé.");

        await _vm.ChargerCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("voyages.xml"));
        Assert.That(_vm.EstOccupe, Is.False);
    }

    /// <summary>
    /// Test : rechercher ; filtre par destination.
    /// </summary>
    [TestCase("Montréal", 1)]
    [TestCase("montreal", 1)]     // sans accent ni majuscule
    [TestCase("QUEBEC", 3)]       // « Québec » apparaît dans trois destinations
    [TestCase("  gasp  ", 1)]     // espaces ignorés, correspondance partielle
    [TestCase("Paris", 0)]
    public void Rechercher_FiltreParDestination(string destination, int attendu)
    {
        _vm.Destination = destination;

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.Voyages, Has.Count.EqualTo(attendu));
    }

    /// <summary>
    /// Test : rechercher ; filtre par type.
    /// </summary>
    [Test]
    public void Rechercher_FiltreParType()
    {
        _vm.TypeSelectionne = "Culturel";

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.Voyages.Select(v => v.Id), Is.EqualTo(new[] { "V001", "V002" }));
    }

    /// <summary>
    /// Test : rechercher ; filtre par budget maximal.
    /// </summary>
    [TestCase("150", 1)]
    [TestCase("250", 2)]          // le budget est inclusif
    [TestCase("250,00", 2)]       // virgule acceptée
    [TestCase("899.99", 4)]
    [TestCase("100", 0)]
    [TestCase("", 4)]             // vide = pas de limite
    public void Rechercher_FiltreParBudgetMaximal(string budget, int attendu)
    {
        _vm.BudgetMaximal = budget;

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_vm.Voyages, Has.Count.EqualTo(attendu));
    }

    /// <summary>
    /// Test : rechercher ; budget invalide ; affiche une erreur et garde la liste.
    /// </summary>
    [TestCase("abc")]
    [TestCase("-5")]
    public void Rechercher_BudgetInvalide_AfficheUneErreurEtGardeLaListe(string budget)
    {
        _vm.BudgetMaximal = budget;

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_vm.Voyages, Has.Count.EqualTo(4));
    }

    /// <summary>
    /// Test : rechercher ; filtre par date de depart.
    /// </summary>
    [Test]
    public void Rechercher_FiltreParDateDeDepart()
    {
        _vm.FiltrerParDate = true;
        _vm.DateDepart = new DateTime(2027, 7, 10);

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.Voyages.Select(v => v.Id), Is.EqualTo(new[] { "V003", "V004" }));
    }

    /// <summary>
    /// Test : rechercher ; date ignoree quand le filtre est desactive.
    /// </summary>
    [Test]
    public void Rechercher_DateIgnoreeQuandLeFiltreEstDesactive()
    {
        _vm.FiltrerParDate = false;
        _vm.DateDepart = new DateTime(2027, 7, 10);

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.Voyages, Has.Count.EqualTo(4));
    }

    /// <summary>
    /// Test : rechercher ; criteres combines ; applique tous les filtres.
    /// </summary>
    [Test]
    public void Rechercher_CriteresCombines_AppliqueTousLesFiltres()
    {
        _vm.Destination = "québec";
        _vm.TypeSelectionne = "Culturel";
        _vm.BudgetMaximal = "200";

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.Voyages.Select(v => v.Id), Is.EqualTo(new[] { "V001" }));
    }

    /// <summary>
    /// Test : rechercher ; ne modifie pas la liste source du service.
    /// </summary>
    [Test]
    public void Rechercher_NeModifiePasLaListeSourceDuService()
    {
        _vm.Destination = "Gaspésie";

        _vm.RechercherCommand.Execute(null);

        Assert.That(_vm.Voyages, Has.Count.EqualTo(1));
        Assert.That(_service.Liste, Has.Count.EqualTo(4));
        Assert.That(_service.NbEnregistrements, Is.EqualTo(0));
    }

    /// <summary>
    /// Test : reinitialiser ; efface les criteres et restaure tous les voyages.
    /// </summary>
    [Test]
    public void Reinitialiser_EffaceLesCriteresEtRestaureTousLesVoyages()
    {
        _vm.Destination = "Gaspésie";
        _vm.TypeSelectionne = "Aventure";
        _vm.BudgetMaximal = "300";
        _vm.FiltrerParDate = true;
        _vm.RechercherCommand.Execute(null);
        Assert.That(_vm.Voyages, Has.Count.EqualTo(0));

        _vm.ReinitialiserCommand.Execute(null);

        Assert.That(_vm.Voyages, Has.Count.EqualTo(4));
        Assert.That(_vm.Destination, Is.Empty);
        Assert.That(_vm.TypeSelectionne, Is.EqualTo(VoyagesViewModel.ToutesCategories));
        Assert.That(_vm.BudgetMaximal, Is.Empty);
        Assert.That(_vm.FiltrerParDate, Is.False);
        Assert.That(_vm.ADesErreurs, Is.False);
    }

    /// <summary>
    /// Test : charger ; reapplique les criteres courants.
    /// </summary>
    [Test]
    public async Task Charger_ReappliqueLesCriteresCourants()
    {
        _vm.Destination = "Gaspésie";
        _vm.RechercherCommand.Execute(null);

        await _vm.ChargerCommand.ExecuterAsync();

        Assert.That(_vm.Voyages, Has.Count.EqualTo(1));
    }

    /// <summary>
    /// Test : ouvrir detail ; navigue avec l identifiant du voyage.
    /// </summary>
    [Test]
    public async Task OuvrirDetail_NavigueAvecLIdentifiantDuVoyage()
    {
        Voyage voyage = _vm.Voyages.First(v => v.Id == "V002");

        await _vm.OuvrirDetailCommand.ExecuterAsync(voyage);

        Assert.That(_navigation.Routes, Is.EqualTo(new[] { VoyagesViewModel.RouteDetailVoyage }));
        Assert.That(_navigation.Parametres[0]![VoyagesViewModel.ParametreVoyageId], Is.EqualTo("V002"));
        Assert.That(_vm.VoyageSelectionne, Is.Null);
    }

    /// <summary>
    /// Test : ouvrir detail ; sans voyage ; ne navigue nul part.
    /// </summary>
    [Test]
    public async Task OuvrirDetail_SansVoyage_NeNavigueNulPart()
    {
        await _vm.OuvrirDetailCommand.ExecuterAsync(null);

        Assert.That(_navigation.Routes, Is.Empty);
    }
}
