using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace AgenceTouristique.Modeles.Xml;

/// <summary>
/// Méthodes utilitaires partagées pour lire et écrire le XML. InvariantCulture garantit le même format sur tous les ordinateurs.
/// </summary>
internal static class XmlOutils
{
    /// <summary>
    /// Transforme le texte en document XML et vérifie le nom de l'élément racine.
    /// </summary>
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

    /// <summary>
    /// Lit un attribut obligatoire. Lance une exception s'il est absent ou vide.
    /// </summary>
    public static string Attribut(XElement e, string nom, string contexte)
        => (string?)e.Attribute(nom) is { Length: > 0 } v
            ? v
            : throw new DonneesXmlException($"{contexte} : l'attribut '{nom}' est manquant.");

    /// <summary>
    /// Lit le texte d'un élément enfant obligatoire. Lance une exception s'il est absent.
    /// </summary>
    public static string Texte(XElement e, string nom, string contexte)
        => e.Element(nom) is { } x
            ? x.Value.Trim()
            : throw new DonneesXmlException($"{contexte} : l'élément <{nom}> est manquant.");

    /// <summary>
    /// Lit un élément facultatif. Retourne une chaîne vide s'il est absent.
    /// </summary>
    public static string TexteOuVide(XElement e, string nom)
        => e.Element(nom)?.Value.Trim() ?? string.Empty;

    /// <summary>
    /// Convertit un texte en nombre entier, avec un message clair en cas d'erreur.
    /// </summary>
    public static int Entier(string valeur, string champ, string contexte)
        => int.TryParse(valeur, NumberStyles.Integer, CultureInfo.InvariantCulture, out int r)
            ? r
            : throw new DonneesXmlException($"{contexte} : '{champ}' n'est pas un entier valide ('{valeur}').");

    /// <summary>
    /// Convertit un texte en nombre décimal (le point est le séparateur).
    /// </summary>
    public static decimal Decimal(string valeur, string champ, string contexte)
        => decimal.TryParse(valeur, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal r)
            ? r
            : throw new DonneesXmlException($"{contexte} : '{champ}' n'est pas un nombre valide ('{valeur}').");

    /// <summary>
    /// Convertit un texte au format ISO 8601 en date.
    /// </summary>
    public static DateTime Date(string valeur, string champ, string contexte)
        => DateTime.TryParse(valeur, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime r)
            ? r
            : throw new DonneesXmlException($"{contexte} : '{champ}' n'est pas une date valide ('{valeur}').");

    /// <summary>
    /// Formate un nombre pour l'écrire dans le XML.
    /// </summary>
    public static string Ecrire(decimal valeur) => valeur.ToString("0.00", CultureInfo.InvariantCulture);
    /// <summary>
    /// Formate un nombre pour l'écrire dans le XML.
    /// </summary>
    public static string Ecrire(int valeur) => valeur.ToString(CultureInfo.InvariantCulture);
    /// <summary>
    /// Formate une date en yyyy-MM-dd.
    /// </summary>
    public static string EcrireDate(DateTime valeur) => valeur.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    /// <summary>
    /// Formate une date avec l'heure.
    /// </summary>
    public static string EcrireDateHeure(DateTime valeur) => valeur.ToString("s", CultureInfo.InvariantCulture);

    /// <summary>
    /// Convertit le document en texte et ajoute la déclaration XML au début.
    /// </summary>
    public static string VersTexte(XDocument document)
        => "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + Environment.NewLine + document.Root;
}
