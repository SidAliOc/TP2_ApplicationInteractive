using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.ViewModeles;

public class ConnexionViewModel : BaseViewModel
{
    public const string RouteVoyages = "//VoyagesPage";
    public const string RouteInscription = "InscriptionPage";

    private readonly IUtilisateurService _utilisateurs;
    private readonly ISessionService _session;
    private readonly INavigationService _navigation;

    private string _courriel = string.Empty;
    private string _motDePasse = string.Empty;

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
            Utilisateur? utilisateur = await _utilisateurs.ObtenirParCourrielAsync(Courriel.Trim());

            if (utilisateur is null || utilisateur.MotDePasse != MotDePasse)
            {
                MessageErreur = "Courriel ou mot de passe incorrect.";
                return;
            }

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

    private async Task AllerInscriptionAsync()
    {
        MessageErreur = string.Empty;
        await _navigation.AllerAsync(RouteInscription);
    }
}
