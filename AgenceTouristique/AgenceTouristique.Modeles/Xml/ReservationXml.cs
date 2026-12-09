using System.Text;
using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Xml;

/// <summary>
/// Convertit les réservations entre le texte XML et les objets C#. La classe ne touche pas aux fichiers, ce qui la rend facile à tester.
/// </summary>
public static class ReservationXml
{
    public const string NomFichier = "reservations.xml";

    /// <summary>
    /// Analyse le texte XML et construit la liste des réservations.
    /// Lance DonneesXmlException si le document ou une valeur obligatoire est invalide.
    /// </summary>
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

    /// <summary>
    /// Transforme la liste des réservations en texte XML prêt à être enregistré.
    /// </summary>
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

    /// <summary>
    /// Convertit le texte du statut en valeur de l'énumération, sans tenir compte des accents, des espaces ni de la casse.
    /// </summary>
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

    /// <summary>
    /// Retire les accents : le texte est décomposé, les marques d'accent sont enlevées, puis il est recomposé.
    /// </summary>
    private static string SansAccents(string s)
    {
        string d = s.Normalize(NormalizationForm.FormD);
        return new string(d.Where(c => System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c)
            != System.Globalization.UnicodeCategory.NonSpacingMark).ToArray()).Normalize(NormalizationForm.FormC);
    }
}
