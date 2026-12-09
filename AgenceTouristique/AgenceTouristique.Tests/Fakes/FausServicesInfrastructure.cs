using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Tests.Fakes;

/// <summary>
/// Fausse navigation pour les tests : elle note les routes demandées sans ouvrir de page.
/// </summary>
public class FausseNavigation : INavigationService
{
    public List<string> Routes { get; } = new();
    public List<IDictionary<string, object>?> Parametres { get; } = new();
    public int NbRetours { get; private set; }

    /// <summary>
    /// Mémorise la route et ses paramètres.
    /// </summary>
    public Task AllerAsync(string route, IDictionary<string, object>? parametres = null)
    {
        Routes.Add(route);
        Parametres.Add(parametres);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Compte le nombre de retours.
    /// </summary>
    public Task RetourAsync()
    {
        NbRetours++;
        return Task.CompletedTask;
    }
}

/// <summary>
/// Faux dialogue : il enregistre les messages et répond selon ReponseConfirmation.
/// </summary>
public class FauxDialogue : IDialogueService
{
    public List<string> Messages { get; } = new();
    public bool ReponseConfirmation { get; set; } = true;

    /// <summary>
    /// Mémorise le message.
    /// </summary>
    public Task AfficherMessageAsync(string titre, string message)
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Retourne la réponse choisie par le test.
    /// </summary>
    public Task<bool> ConfirmerAsync(string titre, string message, string oui = "Oui", string non = "Non")
        => Task.FromResult(ReponseConfirmation);
}

/// <summary>
/// Fausse session en mémoire.
/// </summary>
public class FausseSession : ISessionService
{
    public Utilisateur? UtilisateurCourant { get; set; }
    public bool EstConnecte => UtilisateurCourant is not null;
    /// <summary>
    /// Vide la session.
    /// </summary>
    public void Deconnecter() => UtilisateurCourant = null;
}
