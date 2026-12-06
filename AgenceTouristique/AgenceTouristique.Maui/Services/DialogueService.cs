using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Maui.Services;

public class DialogueService : IDialogueService
{
    private static Page? PageCourante => Shell.Current ?? Application.Current?.Windows.FirstOrDefault()?.Page;

    public Task AfficherMessageAsync(string titre, string message)
        => PageCourante?.DisplayAlertAsync(titre, message, "OK") ?? Task.CompletedTask;

    public async Task<bool> ConfirmerAsync(string titre, string message, string oui = "Oui", string non = "Non")
        => PageCourante is null || await PageCourante.DisplayAlertAsync(titre, message, oui, non);
}
