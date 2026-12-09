using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Xml;
using NUnit.Framework;

namespace AgenceTouristique.Tests.Services;

/// <summary>
/// Tests unitaires (XmlTests). Chaque test suit le modèle : préparer, agir, vérifier.
/// </summary>
[TestFixture]
public class XmlTests
{
    private const string VoyagesValides = """
        <?xml version="1.0" encoding="utf-8"?>
        <voyages>
          <voyage id="V001" type="Culturel">
            <destination>Québec</destination>
            <resume>Vieux-Québec</resume>
            <description>Séjour guidé.</description>
            <dureeJours>3</dureeJours>
            <prixParPersonne>499.99</prixParPersonne>
            <image>quebec.jpg</image>
            <departs>
              <depart date="2027-03-15" placesDisponibles="18" />
              <depart date="2027-04-12" placesDisponibles="24" />
            </departs>
          </voyage>
        </voyages>
        """;

    /// <summary>
    /// Test : lire voyages ; document valide ; charge le voyage et ses departs.
    /// </summary>
    [Test]
    public void LireVoyages_DocumentValide_ChargeLeVoyageEtSesDeparts()
    {
        List<Voyage> voyages = VoyageXml.Lire(VoyagesValides);

        Assert.That(voyages, Has.Count.EqualTo(1));
        Assert.That(voyages[0].Id, Is.EqualTo("V001"));
        Assert.That(voyages[0].PrixParPersonne, Is.EqualTo(499.99m));
        Assert.That(voyages[0].Departs, Has.Count.EqualTo(2));
        Assert.That(voyages[0].Departs[0].PlacesDisponibles, Is.EqualTo(18));
    }

    /// <summary>
    /// Test : lire voyages ; document mal forme ; leve donnees xml exception.
    /// </summary>
    [Test]
    public void LireVoyages_DocumentMalForme_LeveDonneesXmlException()
    {
        const string malForme = "<voyages><voyage id=\"V001\"></voyages>";

        DonneesXmlException ex = Assert.Throws<DonneesXmlException>(() => VoyageXml.Lire(malForme))!;

        Assert.That(ex.Message, Does.Contain("voyages.xml"));
    }

    /// <summary>
    /// Test : lire voyages ; element obligatoire manquant ; message indique le voyage.
    /// </summary>
    [Test]
    public void LireVoyages_ElementObligatoireManquant_MessageIndiqueLeVoyage()
    {
        const string sansDestination = "<voyages><voyage id=\"V009\"><dureeJours>1</dureeJours></voyage></voyages>";

        DonneesXmlException ex = Assert.Throws<DonneesXmlException>(() => VoyageXml.Lire(sansDestination))!;

        Assert.That(ex.Message, Does.Contain("V009").And.Contain("destination"));
    }

    /// <summary>
    /// Test : ecrire et lire voyages ; aller retour ; conserve les donnees.
    /// </summary>
    [Test]
    public void EcrireEtLireVoyages_AllerRetour_ConserveLesDonnees()
    {
        List<Voyage> origine = VoyageXml.Lire(VoyagesValides);

        List<Voyage> relu = VoyageXml.Lire(VoyageXml.Ecrire(origine));

        Assert.That(relu[0].Destination, Is.EqualTo("Québec"));
        Assert.That(relu[0].PrixParPersonne, Is.EqualTo(499.99m));
        Assert.That(relu[0].Departs[1].Date, Is.EqualTo(new DateTime(2027, 4, 12)));
    }

    /// <summary>
    /// Test : lire reservations ; statut texte ; est converti en enum.
    /// </summary>
    [TestCase("Confirmee", StatutReservation.Confirmee)]
    [TestCase("Confirmée", StatutReservation.Confirmee)]
    [TestCase("Annulee", StatutReservation.Annulee)]
    [TestCase("EnAttente", StatutReservation.EnAttente)]
    public void LireReservations_StatutTexte_EstConvertiEnEnum(string texte, StatutReservation attendu)
    {
        string xml = $"""
            <reservations>
              <reservation id="R1" utilisateurId="U1" voyageId="V1">
                <dateDepart>2027-03-15</dateDepart>
                <nombrePlaces>2</nombrePlaces>
                <montantTotal>999.98</montantTotal>
                <statut>{texte}</statut>
                <dateReservation>2027-02-20</dateReservation>
              </reservation>
            </reservations>
            """;

        Assert.That(ReservationXml.Lire(xml)[0].Statut, Is.EqualTo(attendu));
    }

    /// <summary>
    /// Test : lire reservations ; date reservation avec heure ; est acceptee.
    /// </summary>
    [Test]
    public void LireReservations_DateReservationAvecHeure_EstAcceptee()
    {
        string xml = """
            <reservations>
              <reservation id="R1" utilisateurId="U1" voyageId="V1">
                <dateDepart>2027-03-15</dateDepart>
                <nombrePlaces>2</nombrePlaces>
                <montantTotal>999.98</montantTotal>
                <statut>Confirmee</statut>
                <dateReservation>2027-02-20T14:30:00</dateReservation>
              </reservation>
            </reservations>
            """;

        Reservation r = ReservationXml.Lire(xml)[0];

        Assert.That(r.DateReservation, Is.EqualTo(new DateTime(2027, 2, 20, 14, 30, 0)));
        Assert.That(r.MontantTotal, Is.EqualTo(999.98m));
    }
}
