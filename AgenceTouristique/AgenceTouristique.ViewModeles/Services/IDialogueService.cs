namespace AgenceTouristique.ViewModeles.Services;

/// <summary>
/// Contrat des boîtes de dialogue : le ViewModel affiche des messages sans connaître MAUI.
/// </summary>
public interface IDialogueService
{
    /// <summary>
    /// Affiche un message d'information.
    /// </summary>
    Task AfficherMessageAsync(string titre, string message);
    /// <summary>
    /// Pose une question oui/non. Retourne true si l'utilisateur accepte.
    /// </summary>
    Task<bool> ConfirmerAsync(string titre, string message, string oui = "Oui", string non = "Non");
}
