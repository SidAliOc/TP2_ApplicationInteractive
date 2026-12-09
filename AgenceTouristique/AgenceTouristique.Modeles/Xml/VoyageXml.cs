using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Xml;

/// <summary>
/// Convertit les voyages entre le texte XML et les objets C#. La classe ne touche pas aux fichiers, ce qui la rend facile à tester.
/// </summary>
public static class VoyageXml
{
    public const string NomFichier = "voyages.xml";

    /// <summary>
    /// Analyse le texte XML et construit la liste des voyages.
    /// Lance DonneesXmlException si le document ou une valeur obligatoire est invalide.
    /// </summary>
    public static List<Voyage> Lire(string contenuXml)
    {
        XDocument doc = XmlOutils.Analyser(contenuXml, NomFichier, "voyages");
        List<Voyage> liste = new();

        foreach (XElement e in doc.Root!.Elements("voyage"))
        {
            string id = XmlOutils.Attribut(e, "id", "Voyage");
            string ctx = $"Voyage {id}";
            Voyage v = new()
            {
                Id = id,
                Type = (string?)e.Attribute("type") ?? string.Empty,
                Destination = XmlOutils.Texte(e, "destination", ctx),
                Resume = XmlOutils.TexteOuVide(e, "resume"),
                Description = XmlOutils.TexteOuVide(e, "description"),
                DureeJours = XmlOutils.Entier(XmlOutils.Texte(e, "dureeJours", ctx), "dureeJours", ctx),
                PrixParPersonne = XmlOutils.Decimal(XmlOutils.Texte(e, "prixParPersonne", ctx), "prixParPersonne", ctx),
                Image = XmlOutils.TexteOuVide(e, "image")
            };

            foreach (XElement d in e.Element("departs")?.Elements("depart") ?? Enumerable.Empty<XElement>())
            {
                v.Departs.Add(new DepartVoyage
                {
                    Date = XmlOutils.Date(XmlOutils.Attribut(d, "date", ctx), "date", ctx),
                    PlacesDisponibles = XmlOutils.Entier(
                        XmlOutils.Attribut(d, "placesDisponibles", ctx), "placesDisponibles", ctx)
                });
            }
            liste.Add(v);
        }
        return liste;
    }

    /// <summary>
    /// Transforme la liste des voyages en texte XML prêt à être enregistré.
    /// </summary>
    public static string Ecrire(IEnumerable<Voyage> voyages)
        => XmlOutils.VersTexte(new XDocument(
            new XElement("voyages",
                voyages.Select(v => new XElement("voyage",
                    new XAttribute("id", v.Id),
                    new XAttribute("type", v.Type),
                    new XElement("destination", v.Destination),
                    new XElement("resume", v.Resume),
                    new XElement("description", v.Description),
                    new XElement("dureeJours", XmlOutils.Ecrire(v.DureeJours)),
                    new XElement("prixParPersonne", XmlOutils.Ecrire(v.PrixParPersonne)),
                    new XElement("image", v.Image),
                    new XElement("departs",
                        v.Departs.Select(d => new XElement("depart",
                            new XAttribute("date", XmlOutils.EcrireDate(d.Date)),
                            new XAttribute("placesDisponibles", XmlOutils.Ecrire(d.PlacesDisponibles))))))))));
}
