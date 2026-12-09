namespace AgenceTouristique.Modeles.Xml;

/// <summary>
/// Exception propre à l'application pour les problèmes de lecture ou d'écriture XML (RG10). Son message est affiché à l'utilisateur.
/// </summary>
public class DonneesXmlException : Exception
{
    /// <summary>
    /// Crée l'exception avec un message, et au besoin l'erreur d'origine.
    /// </summary>
    public DonneesXmlException(string message) : base(message) { }
    /// <summary>
    /// Crée l'exception avec un message, et au besoin l'erreur d'origine.
    /// </summary>
    public DonneesXmlException(string message, Exception inner) : base(message, inner) { }
}
