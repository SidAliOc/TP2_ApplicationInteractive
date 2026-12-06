using System.Text;
using AgenceTouristique.Modeles.Xml;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Accès aux fichiers XML : copie initiale depuis le paquet (lecture seule)
/// vers FileSystem.AppDataDirectory (modifiable), puis lecture/écriture de cette copie.
/// Aucun chemin absolu : fonctionne sous Windows et Android.
/// </summary>
internal static class StockageXml
{
    private const string DossierPaquet = "Data";

    public static string Chemin(string nomFichier)
        => Path.Combine(FileSystem.AppDataDirectory, nomFichier);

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
