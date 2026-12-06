namespace AgenceTouristique.Modeles.Xml;

/// <summary>
/// Erreur de lecture d'un document XML (RG10). Le message est destiné à l'utilisateur.
/// </summary>
public class DonneesXmlException : Exception
{
    public DonneesXmlException(string message) : base(message) { }
    public DonneesXmlException(string message, Exception inner) : base(message, inner) { }
}
