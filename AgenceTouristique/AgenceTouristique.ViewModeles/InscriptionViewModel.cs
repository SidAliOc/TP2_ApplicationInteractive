using System.Globalization;
using System.Net.Mail;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Logique de la page d'inscription : validation du formulaire et création du compte.
/// </summary>
public class InscriptionViewModel : BaseViewModel
{
    public const int AgeMinimum = 18;

    private readonly IUtilisateurService _utilisateurs;
    private readonly INavigationService _navigation;
    private readonly IDialogueService _dialogue;

    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _courriel = string.Empty;
    private string _ageTexte = string.Empty;
    private string _telephone = string.Empty;
    private string _adresse = string.Empty;
    private string _motDePasse = string.Empty;
    private string _confirmationMotDePasse = string.Empty;

    /// <summary>
    /// Reçoit les services et crée les commandes.
    /// </summary>
    public InscriptionViewModel(IUtilisateurService utilisateurs, INavigationService navigation, IDialogueService dialogue)
    {
        _utilisateurs = utilisateurs;
        _navigation = navigation;
        _dialogue = dialogue;

        CreerCompteCommand = new CommandeAsynchrone(CreerCompteAsync);
        AnnulerCommand = new CommandeAsynchrone(AnnulerAsync);
    }

    public string Nom { get => _nom; set => ModifierPropriete(ref _nom, value); }
    public string Prenom { get => _prenom; set => ModifierPropriete(ref _prenom, value); }
    public string Courriel { get => _courriel; set => ModifierPropriete(ref _courriel, value); }
    /// <summary>L'âge est saisi dans un Entry : on le garde en texte et on le valide.</summary>
    public string AgeTexte { get => _ageTexte; set => ModifierPropriete(ref _ageTexte, value); }
    public string Telephone { get => _telephone; set => ModifierPropriete(ref _telephone, value); }
    public string Adresse { get => _adresse; set => ModifierPropriete(ref _adresse, value); }
    public string MotDePasse { get => _motDePasse; set => ModifierPropriete(ref _motDePasse, value); }
    public string ConfirmationMotDePasse { get => _confirmationMotDePasse; set => ModifierPropriete(ref _confirmationMotDePasse, value); }

    public CommandeAsynchrone CreerCompteCommand { get; }
    public CommandeAsynchrone AnnulerCommand { get; }

    /// <summary>
    /// Vérifie les champs saisis (dont l'âge minimum, RG02). Retourne un message d'erreur ou null, et l'âge converti.
    /// </summary>
    public string? ValiderChamps(out int age)
    {
        age = 0;
        if (string.IsNullOrWhiteSpace(Nom) || string.IsNullOrWhiteSpace(Prenom))
            return "Le nom et le prénom sont obligatoires.";

        if (!CourrielEstValide(Courriel))
            return "Le courriel n'est pas valide.";

        if (!int.TryParse(AgeTexte?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out age))
            return "L'âge doit être un nombre entier.";

        if (age < AgeMinimum)   // RG02
            return $"Vous devez avoir au moins {AgeMinimum} ans pour vous inscrire.";

        if (string.IsNullOrEmpty(MotDePasse))
            return "Le mot de passe est obligatoire.";

        if (MotDePasse != ConfirmationMotDePasse)
            return "Le mot de passe et sa confirmation doivent être identiques.";

        return null;
    }

    /// <summary>
    /// Valide le formulaire, vérifie que le courriel est libre (RG01), enregistre le compte et revient à la connexion.
    /// </summary>
    private async Task CreerCompteAsync()
    {
        MessageErreur = string.Empty;

        string? erreur = ValiderChamps(out int age);
        if (erreur is not null)
        {
            MessageErreur = erreur;
            return;
        }

        try
        {
            EstOccupe = true;
            List<Utilisateur> utilisateurs = await _utilisateurs.ChargerAsync();
            string courriel = Courriel.Trim();

            // RG01 : un courriel appartient à un seul utilisateur.
            if (utilisateurs.Any(u => string.Equals(u.Courriel, courriel, StringComparison.OrdinalIgnoreCase)))
            {
                MessageErreur = "Ce courriel est déjà utilisé.";
                return;
            }

            // Création du nouveau compte avec les valeurs nettoyées (Trim).
            utilisateurs.Add(new Utilisateur
            {
                Id = ProchainId(utilisateurs),
                Nom = Nom.Trim(),
                Prenom = Prenom.Trim(),
                Courriel = courriel,
                Age = age,
                Telephone = Telephone?.Trim() ?? string.Empty,
                Adresse = Adresse?.Trim() ?? string.Empty,
                MotDePasse = MotDePasse
            });

            await _utilisateurs.EnregistrerAsync(utilisateurs);
            await _dialogue.AfficherMessageAsync("Compte créé", "Votre compte a été créé. Vous pouvez vous connecter.");
            await _navigation.RetourAsync();   // retour à la page de connexion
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
    /// Revient à la page précédente sans rien enregistrer.
    /// </summary>
    private Task AnnulerAsync() => _navigation.RetourAsync();

    /// <summary>
    /// Génère un identifiant unique : U suivi du plus grand numéro existant plus un.
    /// </summary>
    internal static string ProchainId(IEnumerable<Utilisateur> existants)
    {
        int max = existants
            .Select(u => u.Id.Length > 1 && int.TryParse(u.Id.AsSpan(1), out int n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return $"U{max + 1:D3}";
    }

    /// <summary>
    /// Vérifie le format du courriel, avec un point obligatoire dans le domaine.
    /// </summary>
    private static bool CourrielEstValide(string? courriel)
    {
        if (string.IsNullOrWhiteSpace(courriel)) return false;
        string c = courriel.Trim();
        try
        {
            MailAddress adresse = new(c);
            // le domaine doit contenir un point (ex. exemple.com)
            return adresse.Address == c && adresse.Host.Contains('.');
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
