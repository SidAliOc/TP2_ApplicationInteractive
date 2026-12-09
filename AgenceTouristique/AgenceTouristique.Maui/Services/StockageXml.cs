using System.Runtime.CompilerServices;
using System.Text;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Gère l'accès aux fichiers XML. Sous Windows on utilise les fichiers du projet ; ailleurs, une copie dans le dossier de données de l'application.
/// </summary>
internal static class StockageXml
{
    private const string DossierPaquet = "Data";

#if WINDOWS
    // [CallerFilePath] = chemin de CE fichier .cs au moment de la compilation (aucun chemin écrit en dur)
    /// <summary>
    /// Calcule le dossier des données à partir de l'emplacement de ce fichier source (Windows).
    /// </summary>
    private static string DossierSource([CallerFilePath] string cheminSource = "")
        => Path.GetFullPath(Path.Combine(
            Path.GetDirectoryName(cheminSource)!, "..", "Resources", "Raw", "Data"));
#endif

    /// <summary>
    /// Retourne le chemin complet d'un fichier selon la plateforme.
    /// </summary>
    public static string Chemin(string nomFichier)
    {
#if WINDOWS
        return Path.Combine(DossierSource(), nomFichier);
#else
        return Path.Combine(FileSystem.AppDataDirectory, nomFichier);
#endif
    }

    /// <summary>
    /// Lit un fichier, en copiant d'abord la version initiale s'il n'existe pas.
    /// </summary>
    public static async Task<string> LireAsync(string nomFichier)
    {
        string chemin = Chemin(nomFichier);
        try
        {
            if (!File.Exists(chemin))
                await CopierFichierInitialAsync(nomFichier, chemin);

            return await File.ReadAllTextAsync(chemin, Encoding.UTF8);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FileNotFoundException)
        {
            throw new DonneesXmlException($"Impossible de lire le fichier {nomFichier} : {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Écrit le contenu en UTF-8 et convertit les erreurs d'accès en DonneesXmlException.
    /// </summary>
    public static async Task EcrireAsync(string nomFichier, string contenu)
    {
        try
        {
            await File.WriteAllTextAsync(Chemin(nomFichier), contenu, new UTF8Encoding(false));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new DonneesXmlException($"Impossible d'enregistrer le fichier {nomFichier} : {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Copie le fichier fourni avec l'application vers sa destination.
    /// </summary>
    private static async Task CopierFichierInitialAsync(string nomFichier, string destination)
    {
        await using Stream source = await FileSystem.OpenAppPackageFileAsync($"{DossierPaquet}/{nomFichier}");
        await using FileStream cible = File.Create(destination);
        await source.CopyToAsync(cible);
    }
}