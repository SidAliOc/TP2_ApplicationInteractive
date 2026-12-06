using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace AgenceTouristique.Modeles.Xml;

/// <summary>Lecture/écriture tolérante et indépendante de la culture (InvariantCulture).</summary>
internal static class XmlOutils
{
    public static XDocument Analyser(string contenu, string nomFichier, string racine)
    {
        XDocument document;
        try
        {
            document = XDocument.Parse(contenu);
        }
        catch (XmlException ex)
        {
            throw new DonneesXmlException(
                $"Le fichier {nomFichier} est mal formé (ligne {ex.LineNumber}, position {ex.LinePosition}).", ex);
        }

        if (document.Root?.Name.LocalName != racine)
            throw new DonneesXmlException($"Le fichier {nomFichier} doit avoir l'élément racine <{racine}>.");

        return document;
    }

    public static string Attribut(XElement e, string nom, string contexte)
        => (string?)e.Attribute(nom) is { Length: > 0 } v
            ? v
            : throw new DonneesXmlException($"{contexte} : l'attribut '{nom}' est manquant.");

    public static string Texte(XElement e, string nom, string contexte)
        => e.Element(nom) is { } x
            ? x.Value.Trim()
            : throw new DonneesXmlException($"{contexte} : l'élément <{nom}> est manquant.");

    public static string TexteOuVide(XElement e, string nom)
        => e.Element(nom)?.Value.Trim() ?? string.Empty;

    public static int Entier(string valeur, string champ, string contexte)
        => int.TryParse(valeur, NumberStyles.Integer, CultureInfo.InvariantCulture, out int r)
            ? r
            : throw new DonneesXmlException($"{contexte} : '{champ}' n'est pas un entier valide ('{valeur}').");

    public static decimal Decimal(string valeur, string champ, string contexte)
        => decimal.TryParse(valeur, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal r)
            ? r
            : throw new DonneesXmlException($"{contexte} : '{champ}' n'est pas un nombre valide ('{valeur}').");

    /// <summary>Accepte "2027-03-15" et "2027-02-20T14:30:00" (ISO 8601).</summary>
    public static DateTime Date(string valeur, string champ, string contexte)
        => DateTime.TryParse(valeur, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime r)
            ? r
            : throw new DonneesXmlException($"{contexte} : '{champ}' n'est pas une date valide ('{valeur}').");

    public static string Ecrire(decimal valeur) => valeur.ToString("0.00", CultureInfo.InvariantCulture);
    public static string Ecrire(int valeur) => valeur.ToString(CultureInfo.InvariantCulture);
    public static string EcrireDate(DateTime valeur) => valeur.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    public static string EcrireDateHeure(DateTime valeur) => valeur.ToString("s", CultureInfo.InvariantCulture);

    public static string VersTexte(XDocument document)
        => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + document.Root;
}
