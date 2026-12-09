using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Logique de la page de connexion : saisie du courriel et du mot de passe, puis navigation.
/// </summary>
public class ConnexionViewModel : BaseViewModel
{
    public const string RouteVoyages = "//VoyagesPage";
    public const string RouteInscription = "InscriptionPage";

    private readonly IUtilisateurService _utilisateurs;
    private readonly ISessionService _session;
    private readonly INavigationService _navigation;

    private string _courriel = string.Empty;
    private string _motDePasse = string.Empty;

    /// <summary>
    /// Reçoit les services par injection de dépendances et crée les commandes.
    /// </summary>
    public ConnexionViewModel(IUtilisateurService utilisateurs, ISessionService session, INavigationService navigation)
    {
        _utilisateurs = utilisateurs;
        _session = session;
        _navigation = navigation;

        SeConnecterCommand = new CommandeAsynchrone(SeConnecterAsync);
        AllerInscriptionCommand = new CommandeAsynchrone(AllerInscriptionAsync);
    }

    public string Courriel { get => _courriel; set => ModifierPropriete(ref _courriel, value); }
    public string MotDePasse { get => _motDePasse; set => ModifierPropriete(ref _motDePasse, value); }

    public CommandeAsynchrone SeConnecterCommand { get; }
    public CommandeAsynchrone AllerInscriptionCommand { get; }

    /// <summary>
    /// Vérifie les champs, cherche l'utilisateur, compare le mot de passe, mémorise la session et ouvre la liste des voyages.
    /// </summary>
    private async Task SeConnecterAsync()
    {
        MessageErreur = string.Empty;

        // Les champs obligatoires sont validés avant toute recherche dans utilisateurs.xml.
        if (string.IsNullOrWhiteSpace(Courriel) || string.IsNullOrWhiteSpace(MotDePasse))
        {
            MessageErreur = "Le courriel et le mot de passe sont obligatoires.";
            return;
        }

        try
        {
            EstOccupe = true;
            // Recherche du compte correspondant au courriel saisi.
            Utilisateur? utilisateur = await _utilisateurs.ObtenirParCourrielAsync(Courriel.Trim());

            if (utilisateur is null || utilisateur.MotDePasse != MotDePasse)
            {
                MessageErreur = "Courriel ou mot de passe incorrect.";
                return;
            }

            // Connexion réussie : on mémorise l'utilisateur et on efface le mot de passe.
            _session.UtilisateurCourant = utilisateur;
            MotDePasse = string.Empty;
            await _navigation.AllerAsync(RouteVoyages);
        }
        catch (DonneesXmlException ex)
        {
            MessageErreur = ex.Message;   // RG10
        }
        finally
        {
            EstOccupe = false;
        }
    }

    /// <summary>
    /// Efface l'erreur et ouvre la page d'inscription.
    /// </summary>
    private async Task AllerInscriptionAsync()
    {
        MessageErreur = string.Empty;
        await _navigation.AllerAsync(RouteInscription);
    }
}
