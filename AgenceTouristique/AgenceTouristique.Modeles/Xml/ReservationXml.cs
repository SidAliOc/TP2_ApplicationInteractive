using System.Text;
using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Xml;

public static class ReservationXml
{
    public const string NomFichier = "reservations.xml";

    public static List<Reservation> Lire(string contenuXml)
    {
        XDocument doc = XmlOutils.Analyser(contenuXml, NomFichier, "reservations");
        List<Reservation> liste = new();

        foreach (XElement e in doc.Root!.Elements("reservation"))
        {
            string id = XmlOutils.Attribut(e, "id", "Réservation");
            string ctx = $"Réservation {id}";
            liste.Add(new Reservation
            {
                Id = id,
                UtilisateurId = XmlOutils.Attribut(e, "utilisateurId", ctx),
                VoyageId = XmlOutils.Attribut(e, "voyageId", ctx),
                DateDepart = XmlOutils.Date(XmlOutils.Texte(e, "dateDepart", ctx), "dateDepart", ctx),
                NombrePlaces = XmlOutils.Entier(XmlOutils.Texte(e, "nombrePlaces", ctx), "nombrePlaces", ctx),
                MontantTotal = XmlOutils.Decimal(XmlOutils.Texte(e, "montantTotal", ctx), "montantTotal", ctx),
                Statut = LireStatut(XmlOutils.Texte(e, "statut", ctx), ctx),
                DateReservation = XmlOutils.Date(XmlOutils.Texte(e, "dateReservation", ctx), "dateReservation", ctx)
            });
        }
        return liste;
    }

    public static string Ecrire(IEnumerable<Reservation> reservations)
        => XmlOutils.VersTexte(new XDocument(
            new XElement("reservations",
                reservations.Select(r => new XElement("reservation",
                    new XAttribute("id", r.Id),
                    new XAttribute("utilisateurId", r.UtilisateurId),
                    new XAttribute("voyageId", r.VoyageId),
                    new XElement("dateDepart", XmlOutils.EcrireDate(r.DateDepart)),
                    new XElement("nombrePlaces", XmlOutils.Ecrire(r.NombrePlaces)),
                    new XElement("montantTotal", XmlOutils.Ecrire(r.MontantTotal)),
                    new XElement("statut", r.Statut.ToString()),
                    new XElement("dateReservation", XmlOutils.EcrireDateHeure(r.DateReservation)))))));

    /// <summary>Accepte « Confirmee » ou « Confirmée », « Annulee » ou « Annulée », « EnAttente ».</summary>
    private static StatutReservation LireStatut(string texte, string contexte)
    {
        string normalise = SansAccents(texte).Replace(" ", "").ToLowerInvariant();
        return normalise switch
        {
            "confirmee" => StatutReservation.Confirmee,
            "annulee" => StatutReservation.Annulee,
            "enattente" => StatutReservation.EnAttente,
            _ => throw new DonneesXmlException($"{contexte} : statut inconnu ('{texte}').")
        };
    }

    private static string SansAccents(string s)
    {
        string d = s.Normalize(NormalizationForm.FormD);
        return new string(d.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
            != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray()).Normalize(NormalizationForm.FormC);
    }
}
