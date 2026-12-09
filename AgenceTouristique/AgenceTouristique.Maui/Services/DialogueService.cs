using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Maui.Services;

/// <summary>
/// Version MAUI des boîtes de dialogue.
/// </summary>
public class DialogueService : IDialogueService
{
    private static Page? PageCourante => Shell.Current ?? Application.Current?.Windows.FirstOrDefault()?.Page;

    /// <summary>
    /// Affiche une alerte avec un bouton OK sur la page courante.
    /// </summary>
    public Task AfficherMessageAsync(string titre, string message)
        => PageCourante?.DisplayAlertAsync(titre, message, "OK") ?? Task.CompletedTask;

    /// <summary>
    /// Affiche une alerte à deux choix. Retourne true par défaut s'il n'y a aucune page.
    /// </summary>
    public async Task<bool> ConfirmerAsync(string titre, string message, string oui = "Oui", string non = "Non")
        => PageCourante is null || await PageCourante.DisplayAlertAsync(titre, message, oui, non);
}
