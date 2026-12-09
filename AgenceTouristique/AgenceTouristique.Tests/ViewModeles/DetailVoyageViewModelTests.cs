using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.Tests.Fakes;
using AgenceTouristique.ViewModeles;
using NUnit.Framework;

namespace AgenceTouristique.Tests.ViewModeles;

/// <summary>
/// Tests unitaires (DetailVoyageViewModelTests). Chaque test suit le modèle : préparer, agir, vérifier.
/// </summary>
[TestFixture]
public class DetailVoyageViewModelTests
{
    private static readonly DateTime Maintenant = new(2027, 1, 1, 10, 0, 0);

    private FauxVoyageService _voyages = null!;
    private FauxReservationService _reservations = null!;
    private FausseSession _session = null!;
    private FauxDialogue _dialogue = null!;
    private DetailVoyageViewModel _vm = null!;
    private Voyage _voyage = null!;
    private DepartVoyage _departPasse = null!;
    private DepartVoyage _departProche = null!;
    private DepartVoyage _departLointain = null!;

    /// <summary>
    /// Exécutée avant chaque test : crée de nouveaux faux services, les données et le ViewModel, pour que les tests restent indépendants.
    /// </summary>
    [SetUp]
    public async Task Initialiser()
    {
        _departPasse = new DepartVoyage { Date = new DateTime(2026, 12, 1), PlacesDisponibles = 20 };
        _departLointain = new DepartVoyage { Date = new DateTime(2027, 4, 12), PlacesDisponibles = 24 };
        _departProche = new DepartVoyage { Date = new DateTime(2027, 3, 15), PlacesDisponibles = 10 };

        _voyage = new Voyage { Id = "V001", Destination = "Montréal, Québec", PrixParPersonne = 150m };
        _voyage.Departs.AddRange(new[] { _departPasse, _departLointain, _departProche });

        _voyages = new FauxVoyageService();
        _voyages.Liste.Add(_voyage);
        _reservations = new FauxReservationService();
        _reservations.Liste.Add(new Reservation { Id = "R004", UtilisateurId = "U002", VoyageId = "V003" });
        _session = new FausseSession { UtilisateurCourant = new Utilisateur { Id = "U001", Nom = "Tremblay" } };
        _dialogue = new FauxDialogue();

        _vm = new DetailVoyageViewModel(_voyages, _reservations, _session, _dialogue, () => Maintenant)
        {
            VoyageId = "V001"
        };
        await _vm.ChargerCommand.ExecuterAsync();
    }

    /// <summary>
    /// Test : charger ; selectionne le depart futur le plus proche.
    /// </summary>
    [Test]
    public void Charger_SelectionneLeDepartFuturLePlusProche()
    {
        Assert.That(_vm.Voyage, Is.SameAs(_voyage));
        Assert.That(_vm.DepartSelectionne, Is.SameAs(_departProche));
        Assert.That(_vm.DepartsFuturs, Is.EqualTo(new[] { _departProche, _departLointain }));   // départ passé exclu
        Assert.That(_vm.PlacesDisponibles, Is.EqualTo(10));
    }

    /// <summary>
    /// Test : charger ; voyage inconnu ; affiche un message.
    /// </summary>
    [Test]
    public async Task Charger_VoyageInconnu_AfficheUnMessage()
    {
        _vm.VoyageId = "V999";

        await _vm.ChargerCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_vm.EstOccupe, Is.False);
    }

    /// <summary>
    /// Test : charger ; erreur de lecture xml ; affiche un message sans planter.
    /// </summary>
    [Test]
    public async Task Charger_ErreurDeLectureXml_AfficheUnMessageSansPlanter()
    {
        _voyages.ErreurACharger = new DonneesXmlException("Le fichier voyages.xml est mal formé.");

        await _vm.ChargerCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("voyages.xml"));
        Assert.That(_vm.EstOccupe, Is.False);
    }

    /// <summary>
    /// Test : changer de depart ; met a jour les places disponibles.
    /// </summary>
    [Test]
    public void ChangerDeDepart_MetAJourLesPlacesDisponibles()
    {
        List<string?> notifications = new();
        _vm.PropertyChanged += (_, e) => notifications.Add(e.PropertyName);

        _vm.DepartSelectionne = _departLointain;

        Assert.That(_vm.PlacesDisponibles, Is.EqualTo(24));
        Assert.That(notifications, Does.Contain(nameof(DetailVoyageViewModel.PlacesDisponibles)));
    }

    /// <summary>
    /// Test : montant total ; est le prix multiplie par la quantite.
    /// </summary>
    [TestCase("1", 150.00)]
    [TestCase("2", 300.00)]
    [TestCase("4", 600.00)]
    [TestCase("0", 0.00)]       // quantité invalide : pas de total
    [TestCase("abc", 0.00)]
    public void MontantTotal_EstLePrixMultiplieParLaQuantite(string quantite, double attendu)
    {
        _vm.QuantiteTexte = quantite;

        Assert.That(_vm.MontantTotal, Is.EqualTo((decimal)attendu));
    }

    /// <summary>
    /// Test : montant total ; est recalcule quand le prix change.
    /// </summary>
    [Test]
    public void MontantTotal_EstRecalculeQuandLePrixChange()
    {
        _vm.QuantiteTexte = "2";

        _voyage.PrixParPersonne = 200m;

        Assert.That(_vm.MontantTotal, Is.EqualTo(400m));
    }

    /// <summary>
    /// Test : reserver ; places suffisantes ; cree la reservation et reduit les places.
    /// </summary>
    [Test]
    public async Task Reserver_PlacesSuffisantes_CreeLaReservationEtReduitLesPlaces()
    {
        _vm.QuantiteTexte = "3";

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(7));
        Assert.That(_vm.PlacesDisponibles, Is.EqualTo(7));

        Reservation r = _reservations.Liste.Single(x => x.Id == "R005");
        Assert.That(r.UtilisateurId, Is.EqualTo("U001"));
        Assert.That(r.VoyageId, Is.EqualTo("V001"));
        Assert.That(r.DateDepart, Is.EqualTo(new DateTime(2027, 3, 15)));
        Assert.That(r.NombrePlaces, Is.EqualTo(3));
        Assert.That(r.MontantTotal, Is.EqualTo(450m));
        Assert.That(r.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(r.DateReservation, Is.EqualTo(Maintenant));
        Assert.That(_dialogue.Messages, Has.Count.EqualTo(1));
    }

    /// <summary>
    /// Test : reserver ; enregistre les deux fichiers.
    /// </summary>
    [Test]
    public async Task Reserver_EnregistreLesDeuxFichiers()
    {
        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_voyages.NbEnregistrements, Is.EqualTo(1));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(1));
    }

    /// <summary>
    /// Test : reserver ; places insuffisantes ; refuse la reservation.
    /// </summary>
    [Test]
    public async Task Reserver_PlacesInsuffisantes_RefuseLaReservation()
    {
        _vm.QuantiteTexte = "11";   // il reste 10 places

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("10"));
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_reservations.Liste, Has.Count.EqualTo(1));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
        Assert.That(_voyages.NbEnregistrements, Is.EqualTo(0));
    }

    /// <summary>
    /// Test : reserver ; toute les places ; est accepte.
    /// </summary>
    [Test]
    public async Task Reserver_TouteLesPlaces_EstAccepte()
    {
        _vm.QuantiteTexte = "10";

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(0));
        Assert.That(_vm.AucunePlaceDisponible, Is.True);
        Assert.That(_vm.ReserverCommand.CanExecute(null), Is.False);   // bouton désactivé : départ complet
    }

    /// <summary>
    /// Test : reserver ; quantite invalide ; refuse la reservation.
    /// </summary>
    [TestCase("0")]
    [TestCase("-2")]
    [TestCase("abc")]
    [TestCase("")]
    [TestCase("1,5")]
    public async Task Reserver_QuantiteInvalide_RefuseLaReservation(string quantite)
    {
        _vm.QuantiteTexte = quantite;

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
    }

    /// <summary>
    /// Test : reserver ; sans utilisateur connecte ; refuse la reservation.
    /// </summary>
    [Test]
    public async Task Reserver_SansUtilisateurConnecte_RefuseLaReservation()
    {
        _session.Deconnecter();

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("connecté"));
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
    }

    /// <summary>
    /// Test : reserver ; depart passe ; refuse la reservation.
    /// </summary>
    [Test]
    public async Task Reserver_DepartPasse_RefuseLaReservation()
    {
        _vm.DepartSelectionne = _departPasse;

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_departPasse.PlacesDisponibles, Is.EqualTo(20));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
    }

    /// <summary>
    /// Test : reserver ; erreur d enregistrement ; restaure les places.
    /// </summary>
    [Test]
    public async Task Reserver_ErreurDEnregistrement_RestaureLesPlaces()
    {
        _reservations.ErreurAEnregistrer = new DonneesXmlException("Impossible d'enregistrer le fichier reservations.xml.");
        _vm.QuantiteTexte = "2";

        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("reservations.xml"));
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_vm.EstOccupe, Is.False);
    }

    /// <summary>
    /// Test : reserver ; deux reservations ; obtiennent des identifiants uniques.
    /// </summary>
    [Test]
    public async Task Reserver_DeuxReservations_ObtiennentDesIdentifiantsUniques()
    {
        await _vm.ReserverCommand.ExecuterAsync();
        await _vm.ReserverCommand.ExecuterAsync();

        Assert.That(_reservations.Liste.Select(r => r.Id), Is.EqualTo(new[] { "R004", "R005", "R006" }));
        Assert.That(_departProche.PlacesDisponibles, Is.EqualTo(8));
    }

    /// <summary>
    /// Test : reserver ; bouton desactive quand aucune depart n est selectionne.
    /// </summary>
    [Test]
    public void Reserver_BoutonDesactiveQuandAucuneDepartNEstSelectionne()
    {
        _vm.DepartSelectionne = null;

        Assert.That(_vm.ReserverCommand.CanExecute(null), Is.False);
    }
}
