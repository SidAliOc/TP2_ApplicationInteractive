namespace AgenceTouristique.ViewModeles.Services;

/// <summary>Abstraction des boîtes de dialogue (implémentée dans le projet MAUI).</summary>
public interface IDialogueService
{
    Task AfficherMessageAsync(string titre, string message);
    Task<bool> ConfirmerAsync(string titre, string message, string oui = "Oui", string non = "Non");
}
