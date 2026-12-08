using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.Tests.Fakes;
using AgenceTouristique.ViewModeles;
using NUnit.Framework;

namespace AgenceTouristique.Tests.ViewModeles;

[TestFixture]
public class ReservationsViewModelTests
{
    private static readonly DateTime Maintenant = new(2027, 1, 1, 10, 0, 0);

    private FauxVoyageService _voyages = null!;
    private FauxReservationService _reservations = null!;
    private FausseSession _session = null!;
    private FauxDialogue _dialogue = null!;
    private ReservationsViewModel _vm = null!;
    private DepartVoyage _depart = null!;
    private Reservation _future = null!;
    private Reservation _passee = null!;
    private Reservation _annulee = null!;
    private Reservation _autreUtilisateur = null!;

    [SetUp]
    public async Task Initialiser()
    {
        _depart = new DepartVoyage { Date = new DateTime(2027, 3, 15), PlacesDisponibles = 10 };
        DepartVoyage departPasse = new() { Date = new DateTime(2026, 12, 1), PlacesDisponibles = 5 };
        Voyage voyage = new() { Id = "V001", Destination = "Montréal, Québec", PrixParPersonne = 150m };
        voyage.Departs.AddRange(new[] { _depart, departPasse });

        _voyages = new FauxVoyageService();
        _voyages.Liste.Add(voyage);

        _future = Creer("R001", "U001", new DateTime(2027, 3, 15), 2, StatutReservation.Confirmee, new DateTime(2026, 12, 10));
        _passee = Creer("R002", "U001", new DateTime(2026, 12, 1), 1, StatutReservation.Confirmee, new DateTime(2026, 11, 1));
        _annulee = Creer("R003", "U001", new DateTime(2027, 3, 15), 3, StatutReservation.Annulee, new DateTime(2026, 12, 20));
        _autreUtilisateur = Creer("R004", "U002", new DateTime(2027, 3, 15), 4, StatutReservation.Confirmee, new DateTime(2026, 12, 11));

        _reservations = new FauxReservationService();
        _reservations.Liste.AddRange(new[] { _future, _passee, _annulee, _autreUtilisateur });

        _session = new FausseSession { UtilisateurCourant = new Utilisateur { Id = "U001" } };
        _dialogue = new FauxDialogue();

        _vm = new ReservationsViewModel(_reservations, _voyages, _session, _dialogue, () => Maintenant);
        await _vm.ChargerCommand.ExecuterAsync();
    }

    private static Reservation Creer(string id, string utilisateurId, DateTime depart, int places,
        StatutReservation statut, DateTime dateReservation)
        => new()
        {
            Id = id, UtilisateurId = utilisateurId, VoyageId = "V001", DateDepart = depart,
            NombrePlaces = places, MontantTotal = places * 150m, Statut = statut, DateReservation = dateReservation
        };

    [Test]
    public void Charger_AfficheSeulementLesReservationsDeLUtilisateurConnecte()
    {
        Assert.That(_vm.Reservations, Is.EquivalentTo(new[] { _future, _passee, _annulee }));
        Assert.That(_vm.Reservations, Does.Not.Contain(_autreUtilisateur));
    }

    [Test]
    public void Charger_RenseigneLaDestinationEtTrieLesPlusRecentesDAbord()
    {
        Assert.That(_vm.Reservations.Select(r => r.Id), Is.EqualTo(new[] { "R003", "R001", "R002" }));
        Assert.That(_vm.Reservations.All(r => r.Destination == "Montréal, Québec"), Is.True);
    }

    [Test]
    public async Task Charger_SansUtilisateurConnecte_AfficheUnMessage()
    {
        _session.Deconnecter();

        await _vm.ChargerCommand.ExecuterAsync();

        Assert.That(_vm.Reservations, Is.Empty);
        Assert.That(_vm.MessageErreur, Does.Contain("connecté"));
    }

    [Test]
    public async Task Charger_ErreurDeLectureXml_AfficheUnMessageSansPlanter()
    {
        _voyages.ErreurACharger = new DonneesXmlException("Le fichier voyages.xml est mal formé.");

        await _vm.ChargerCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("voyages.xml"));
        Assert.That(_vm.EstOccupe, Is.False);
    }

    [Test]
    public async Task Annuler_ReservationFuture_ChangeLeStatutEtRemetLesPlaces()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_future.Statut, Is.EqualTo(StatutReservation.Annulee));
        Assert.That(_future.StatutAffiche, Is.EqualTo("Annulée"));
        Assert.That(_depart.PlacesDisponibles, Is.EqualTo(12));   // 10 + exactement les 2 places réservées (RG07)
        Assert.That(_dialogue.Messages, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task Annuler_EnregistreLesDeuxFichiers()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(_voyages.NbEnregistrements, Is.EqualTo(1));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(1));
        Assert.That(_reservations.Liste.Single(r => r.Id == "R001").Statut, Is.EqualTo(StatutReservation.Annulee));
    }

    [Test]
    public async Task Annuler_NeToucheQueLaReservationVisee()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(_autreUtilisateur.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(_passee.Statut, Is.EqualTo(StatutReservation.Confirmee));
    }

    [Test]
    public async Task Annuler_DeuxFois_RefuseLaSecondeAnnulation()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);
        _vm.MessageErreur = string.Empty;

        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(_depart.PlacesDisponibles, Is.EqualTo(12));   // places remises une seule fois (RG08)
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(1));
        Assert.That(_vm.AnnulerReservationCommand.CanExecute(_future), Is.False);
    }

    // Le bouton est désactivé (CanExecute faux) : la commande ne s'exécute pas et rien n'est modifié.
    [Test]
    public async Task Annuler_ReservationDejaAnnulee_NeChangeRien()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_annulee);

        Assert.That(_vm.AnnulerReservationCommand.CanExecute(_annulee), Is.False);   // RG08
        Assert.That(_depart.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
    }

    [Test]
    public async Task Annuler_DepartPasse_RefuseLAnnulation()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_passee);

        Assert.That(_vm.AnnulerReservationCommand.CanExecute(_passee), Is.False);    // RG09
        Assert.That(_passee.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(_voyages.NbEnregistrements, Is.EqualTo(0));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
    }

    [Test]
    public async Task Annuler_ReservationDUnAutreUtilisateur_EstRefusee()
    {
        await _vm.AnnulerReservationCommand.ExecuterAsync(_autreUtilisateur);

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_autreUtilisateur.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(_depart.PlacesDisponibles, Is.EqualTo(10));
    }

    [Test]
    public async Task Annuler_ConfirmationRefusee_NeChangeRien()
    {
        _dialogue.ReponseConfirmation = false;

        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(_future.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(_depart.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_reservations.NbEnregistrements, Is.EqualTo(0));
    }

    [Test]
    public async Task Annuler_ErreurDEnregistrement_RestaureLeStatutEtLesPlaces()
    {
        _reservations.ErreurAEnregistrer = new DonneesXmlException("Impossible d'enregistrer le fichier reservations.xml.");

        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(_vm.MessageErreur, Does.Contain("reservations.xml"));
        Assert.That(_future.Statut, Is.EqualTo(StatutReservation.Confirmee));
        Assert.That(_depart.PlacesDisponibles, Is.EqualTo(10));
        Assert.That(_vm.EstOccupe, Is.False);
    }

    [Test]
    public async Task Annuler_NotifieLeChangementDeStatutPourLaVue()
    {
        List<string?> notifications = new();
        _future.PropertyChanged += (_, e) => notifications.Add(e.PropertyName);

        await _vm.AnnulerReservationCommand.ExecuterAsync(_future);

        Assert.That(notifications, Does.Contain(nameof(Reservation.StatutAffiche)));
    }

    // Bouton « Annuler » : actif seulement pour une réservation confirmée dont le départ est futur.
    [TestCase(StatutReservation.Confirmee, 2027, 3, 15, true)]
    [TestCase(StatutReservation.Confirmee, 2026, 12, 1, false)]   // départ passé
    [TestCase(StatutReservation.Confirmee, 2027, 1, 1, false)]    // départ aujourd'hui : plus futur
    [TestCase(StatutReservation.Annulee, 2027, 3, 15, false)]     // déjà annulée
    [TestCase(StatutReservation.EnAttente, 2027, 3, 15, false)]
    public void CanExecute_DependDuStatutEtDeLaDateDeDepart(StatutReservation statut, int annee, int mois, int jour, bool attendu)
    {
        Reservation r = Creer("R100", "U001", new DateTime(annee, mois, jour), 1, statut, Maintenant);

        Assert.That(_vm.AnnulerReservationCommand.CanExecute(r), Is.EqualTo(attendu));
    }

    [Test]
    public void CanExecute_SansParametre_EstFaux()
    {
        Assert.That(_vm.AnnulerReservationCommand.CanExecute(null), Is.False);
    }
}
