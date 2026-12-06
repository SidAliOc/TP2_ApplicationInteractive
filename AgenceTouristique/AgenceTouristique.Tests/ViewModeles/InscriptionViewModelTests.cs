using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Tests.Fakes;
using AgenceTouristique.ViewModeles;
using NUnit.Framework;

namespace AgenceTouristique.Tests.ViewModeles;

[TestFixture]
public class InscriptionViewModelTests
{
    private FauxUtilisateurService _service = null!;
    private FausseNavigation _navigation = null!;
    private FauxDialogue _dialogue = null!;
    private InscriptionViewModel _vm = null!;

    [SetUp]
    public void Initialiser()
    {
        _service = new FauxUtilisateurService();
        _service.Liste.Add(new Utilisateur
        {
            Id = "U001", Nom = "Tremblay", Prenom = "Marie", Courriel = "marie@example.com",
            Age = 28, MotDePasse = "Demo123!"
        });
        _navigation = new FausseNavigation();
        _dialogue = new FauxDialogue();
        _vm = new InscriptionViewModel(_service, _navigation, _dialogue);
    }

    private void RemplirFormulaireValide()
    {
        _vm.Nom = "Gagnon";
        _vm.Prenom = "Luc";
        _vm.Courriel = "luc@example.com";
        _vm.AgeTexte = "25";
        _vm.Telephone = "514-555-0000";
        _vm.Adresse = "1 rue Test";
        _vm.MotDePasse = "Secret1!";
        _vm.ConfirmationMotDePasse = "Secret1!";
    }

    [Test]
    public async Task CreerCompte_CourrielDejaUtilise_RefuseLInscription()
    {
        RemplirFormulaireValide();
        _vm.Courriel = "MARIE@example.com";   // même courriel, casse différente (RG01)

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("déjà utilisé"));
        Assert.That(_service.Liste, Has.Count.EqualTo(1));
        Assert.That(_service.NbEnregistrements, Is.EqualTo(0));
    }

    [TestCase("17")]
    [TestCase("0")]
    [TestCase("-5")]
    [TestCase("abc")]
    [TestCase("")]
    public async Task CreerCompte_AgeInvalide_RefuseLInscription(string age)
    {
        RemplirFormulaireValide();
        _vm.AgeTexte = age;

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.True);
        Assert.That(_service.NbEnregistrements, Is.EqualTo(0));
    }

    [Test]
    public async Task CreerCompte_AgeExactement18_EstAccepte()
    {
        RemplirFormulaireValide();
        _vm.AgeTexte = "18";

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_service.Liste, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task CreerCompte_InscriptionValide_AjouteEtEnregistreLUtilisateur()
    {
        RemplirFormulaireValide();

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.ADesErreurs, Is.False);
        Assert.That(_service.NbEnregistrements, Is.EqualTo(1));
        Assert.That(_service.Liste, Has.Count.EqualTo(2));
        Utilisateur nouveau = _service.Liste[1];
        Assert.That(nouveau.Id, Is.EqualTo("U002"));
        Assert.That(nouveau.Courriel, Is.EqualTo("luc@example.com"));
        Assert.That(nouveau.Age, Is.EqualTo(25));
    }

    [Test]
    public async Task CreerCompte_InscriptionValide_RetourneALaPageDeConnexion()
    {
        RemplirFormulaireValide();

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_navigation.NbRetours, Is.EqualTo(1));
        Assert.That(_dialogue.Messages, Has.Count.EqualTo(1));
    }

    [Test]
    public async Task CreerCompte_MotsDePasseDifferents_RefuseLInscription()
    {
        RemplirFormulaireValide();
        _vm.ConfirmationMotDePasse = "Autre";

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("identiques"));
        Assert.That(_service.NbEnregistrements, Is.EqualTo(0));
    }

    [TestCase("pasuncourriel")]
    [TestCase("a@b")]
    [TestCase("")]
    public async Task CreerCompte_CourrielInvalide_RefuseLInscription(string courriel)
    {
        RemplirFormulaireValide();
        _vm.Courriel = courriel;

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.MessageErreur, Does.Contain("courriel"));
        Assert.That(_service.NbEnregistrements, Is.EqualTo(0));
    }

    [Test]
    public async Task CreerCompte_PendantLOperation_EstOccupeRedevientFauxApres()
    {
        RemplirFormulaireValide();

        await _vm.CreerCompteCommand.ExecuterAsync();

        Assert.That(_vm.EstOccupe, Is.False);
    }

    [Test]
    public async Task Annuler_RetourneALaPagePrecedente()
    {
        await _vm.AnnulerCommand.ExecuterAsync();

        Assert.That(_navigation.NbRetours, Is.EqualTo(1));
    }
}
