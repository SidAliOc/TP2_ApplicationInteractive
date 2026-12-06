using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.Tests.Fakes;

public class FausseNavigation : INavigationService
{
    public List<string> Routes { get; } = new();
    public List<IDictionary<string, object>?> Parametres { get; } = new();
    public int NbRetours { get; private set; }

    public Task AllerAsync(string route, IDictionary<string, object>? parametres = null)
    {
        Routes.Add(route);
        Parametres.Add(parametres);
        return Task.CompletedTask;
    }

    public Task RetourAsync()
    {
        NbRetours++;
        return Task.CompletedTask;
    }
}

public class FauxDialogue : IDialogueService
{
    public List<string> Messages { get; } = new();
    public bool ReponseConfirmation { get; set; } = true;

    public Task AfficherMessageAsync(string titre, string message)
    {
        Messages.Add(message);
        return Task.CompletedTask;
    }

    public Task<bool> ConfirmerAsync(string titre, string message, string oui = "Oui", string non = "Non")
        => Task.FromResult(ReponseConfirmation);
}

public class FausseSession : ISessionService
{
    public Utilisateur? UtilisateurCourant { get; set; }
    public bool EstConnecte => UtilisateurCourant is not null;
    public void Deconnecter() => UtilisateurCourant = null;
}
