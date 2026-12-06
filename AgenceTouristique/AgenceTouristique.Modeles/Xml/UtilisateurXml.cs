using System.Xml.Linq;
using AgenceTouristique.Modeles.Modeles;

namespace AgenceTouristique.Modeles.Xml;

public static class UtilisateurXml
{
    public const string NomFichier = "utilisateurs.xml";

    public static List<Utilisateur> Lire(string contenuXml)
    {
        XDocument doc = XmlOutils.Analyser(contenuXml, NomFichier, "utilisateurs");
        List<Utilisateur> liste = new();

        foreach (XElement e in doc.Root!.Elements("utilisateur"))
        {
            string id = XmlOutils.Attribut(e, "id", "Utilisateur");
            string ctx = $"Utilisateur {id}";
            liste.Add(new Utilisateur
            {
                Id = id,
                Nom = XmlOutils.Texte(e, "nom", ctx),
                Prenom = XmlOutils.Texte(e, "prenom", ctx),
                Courriel = XmlOutils.Texte(e, "courriel", ctx),
                Age = XmlOutils.Entier(XmlOutils.Texte(e, "age", ctx), "age", ctx),
                Telephone = XmlOutils.TexteOuVide(e, "telephone"),
                Adresse = XmlOutils.TexteOuVide(e, "adresse"),
                MotDePasse = XmlOutils.Texte(e, "motDePasse", ctx)
            });
        }
        return liste;
    }

    public static string Ecrire(IEnumerable<Utilisateur> utilisateurs)
        => XmlOutils.VersTexte(new XDocument(
            new XElement("utilisateurs",
                utilisateurs.Select(u => new XElement("utilisateur",
                    new XAttribute("id", u.Id),
                    new XElement("nom", u.Nom),
                    new XElement("prenom", u.Prenom),
                    new XElement("courriel", u.Courriel),
                    new XElement("age", XmlOutils.Ecrire(u.Age)),
                    new XElement("telephone", u.Telephone),
                    new XElement("adresse", u.Adresse),
                    new XElement("motDePasse", u.MotDePasse))))));
}
