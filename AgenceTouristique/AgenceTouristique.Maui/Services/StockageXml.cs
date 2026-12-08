using System.Runtime.CompilerServices;
using System.Text;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Windows : lit/écrit directement les XML du projet (Resources/Raw/Data), un seul fichier par entité.
/// Autres plateformes (Android) : copie initiale dans AppDataDirectory, car le projet n'y est pas accessible.
/// </summary>
internal static class StockageXml
{
    private const string DossierPaquet = "Data";

#if WINDOWS
    // [CallerFilePath] = chemin de CE fichier .cs au moment de la compilation (aucun chemin écrit en dur)
    private static string DossierSource([CallerFilePath] string cheminSource = "")
        => Path.GetFullPath(Path.Combine(
            Path.GetDirectoryName(cheminSource)!, "..", "Resources", "Raw", "Data"));
#endif

    public static string Chemin(string nomFichier)
    {
#if WINDOWS
        return Path.Combine(DossierSource(), nomFichier);
#else
        return Path.Combine(FileSystem.AppDataDirectory, nomFichier);
#endif
    }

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

    private static async Task CopierFichierInitialAsync(string nomFichier, string destination)
    {
        await using Stream source = await FileSystem.OpenAppPackageFileAsync($"{DossierPaquet}/{nomFichier}");
        await using FileStream cible = File.Create(destination);
        await source.CopyToAsync(cible);
    }
}