using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.Tests.Fakes;
using AgenceTouristique.ViewModeles;
using NUnit.Framework;

namespace AgenceTouristique.Tests.ViewModeles;

[TestFixture]
public class ConnexionViewModelTests
{
    private FauxUtilisateurService _service = null!;
    private FausseSession _session = null!;
    private FausseNavigation _navigation = null!;
    private ConnexionViewModel _vm = null!;

    [SetUp]
    public void Initialiser()
    {
        _service = new FauxUtilisateurService();
        _service.Liste.Add(new Utilisateur
        {
            Id = "U001", Nom = "Tremblay", Prenom = "Marie", Courriel = "marie@example.com",
            Age = 28, MotDePasse = "Demo123!"
        });
        _session = new FausseSession();
        _navigation = new FausseNavigation();
        _vm = new ConnexionViewModel(_service, _session, _navigation);
    }

    [TestCase("", "")]
    [TestCase("marie@example.com", "")]
    [TestCase("", "Demo123!")]
    [TestCase("   ", "   ")]
    public async Task SeConnecter_ChampsObligatoiresVides_AfficheUneErreur(string courriel, string motDePasse)
    {
        _vm.Courriel = courriel;
        _vm.MotDePasse = motDePasse;

        await _vm.SeConnecterCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_session.EstConnecte, Is.False);
        Assert.That(_navigation.Routes, Has.Count.EqualTo(0));
    }

    [Test]
    public async Task SeConnecter_MotDePasseIncorrect_RefuseLaConnexion()
    {
        _vm.Courriel = "marie@example.com";
        _vm.MotDePasse = "mauvais";

        await _vm.SeConnecterCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("incorrect"));
        Assert.That(_session.EstConnecte, Is.False);
    }

    [Test]
    public async Task SeConnecter_CourrielInconnu_RefuseLaConnexion()
    {
        _vm.Courriel = "inconnu@example.com";
        _vm.MotDePasse = "Demo123!";

        await _vm.SeConnecterCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("incorrect"));
        Assert.That(_session.EstConnecte, Is.False);
    }

    [Test]
    public async Task SeConnecter_IdentifiantsValides_MemoriseLUtilisateurEtNavigueVersLesVoyages()
    {
        _vm.Courriel = "marie@example.com";
        _vm.MotDePasse = "Demo123!";

        await _vm.SeConnecterCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_session.UtilisateurCourant, Is.Not.Null);
        Assert.That(_session.UtilisateurCourant!.Id, Is.EqualTo("U001"));
        Assert.That(_navigation.Routes, Has.Count.EqualTo(1));
        Assert.That(_navigation.Routes[0], Is.EqualTo(ConnexionViewModel.RouteVoyages));
    }

    [Test]
    public async Task SeConnecter_ErreurDeLectureXml_AfficheUnMessageSansPlanter()
    {
        _service.ErreurACharger = new DonneesXmlException("Le fichier utilisateurs.xml est mal formé.");
        _vm.Courriel = "marie@example.com";
        _vm.MotDePasse = "Demo123!";

        await _vm.SeConnecterCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("utilisateurs.xml"));
        Assert.That(_vm.EstOccupe, Is.False);
    }

    [Test]
    public async Task AllerInscription_NavigueVersLaPageInscription()
    {
        await _vm.AllerInscriptionCommand.ExecuterAsync();

        Assert.That(_navigation.Routes, Has.Count.EqualTo(1));
        Assert.That(_navigation.Routes[0], Is.EqualTo(ConnexionViewModel.RouteInscription));
    }
}
