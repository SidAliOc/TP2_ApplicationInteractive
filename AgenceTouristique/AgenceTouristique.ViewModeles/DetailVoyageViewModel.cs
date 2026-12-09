using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Logique de la page de détail : affiche un voyage, ses départs, calcule le montant et effectue la réservation.
/// </summary>
public class DetailVoyageViewModel : BaseViewModel
{
    private readonly IVoyageService _voyages;
    private readonly IReservationService _reservations;
    private readonly ISessionService _session;
    private readonly IDialogueService _dialogue;
    private readonly Func<DateTime> _maintenant;

    private string _voyageId = string.Empty;
    private Voyage? _voyage;
    private DepartVoyage? _departSelectionne;
    private string _quantiteTexte = "1";

    /// <summary>
    /// Reçoit les services et crée les commandes. Le paramètre maintenant permet de fixer l'heure dans les tests.
    /// </summary>
    /// <param name="maintenant">Horloge injectable pour les tests (par défaut : DateTime.Now).</param>
    public DetailVoyageViewModel(IVoyageService voyages, IReservationService reservations,
        ISessionService session, IDialogueService dialogue, Func<DateTime>? maintenant = null)
    {
        _voyages = voyages;
        _reservations = reservations;
        _session = session;
        _dialogue = dialogue;
        _maintenant = maintenant ?? (() => DateTime.Now);

        ChargerCommand = new CommandeAsynchrone(ChargerAsync);
        ReserverCommand = new CommandeAsynchrone(ReserverAsync, PeutReserver);
    }

    /// <summary>Identifiant reçu par la navigation (paramètre « voyageId »).</summary>
    public string VoyageId { get => _voyageId; set => ModifierPropriete(ref _voyageId, value); }

    public Voyage? Voyage
    {
        get => _voyage;
        private set
        {
            if (_voyage is not null) _voyage.PropertyChanged -= VoyageModifie;
            if (!ModifierPropriete(ref _voyage, value)) return;
            if (_voyage is not null) _voyage.PropertyChanged += VoyageModifie;
            NotifierMontant();
            ReserverCommand.NotifierCanExecuteChanged();
        }
    }

    /// <summary>Départs futurs seulement : un départ passé ne peut pas être réservé (RG03).</summary>
    public ObservableCollection<DepartVoyage> DepartsFuturs { get; } = new();

    public DepartVoyage? DepartSelectionne
    {
        get => _departSelectionne;
        set
        {
            DepartVoyage? ancien = _departSelectionne;
            if (!ModifierPropriete(ref _departSelectionne, value)) return;

            if (ancien is not null) ancien.PropertyChanged -= DepartModifie;
            if (_departSelectionne is not null) _departSelectionne.PropertyChanged += DepartModifie;
            NotifierDisponibilites();
        }
    }

    /// <summary>La quantité est saisie dans un Entry : on garde le texte et on le valide.</summary>
    public string QuantiteTexte
    {
        get => _quantiteTexte;
        set { if (ModifierPropriete(ref _quantiteTexte, value)) NotifierMontant(); }
    }

    public int PlacesDisponibles => DepartSelectionne?.PlacesDisponibles ?? 0;
    public bool AucunePlaceDisponible => DepartSelectionne is null || DepartSelectionne.EstComplet;
    public bool AucunDepartFutur => Voyage is not null && DepartsFuturs.Count == 0;

    /// <summary>RG05 : prix par personne x nombre de places (0 si la quantité est invalide).</summary>
    public decimal MontantTotal
        => Voyage is not null && TryLireQuantite(out int q) ? CalculerMontant(Voyage.PrixParPersonne, q) : 0m;

    public string MontantTotalAffiche => $"{MontantTotal:0.00} $";

    public CommandeAsynchrone ChargerCommand { get; }
    public CommandeAsynchrone ReserverCommand { get; }

    /// <summary>
    /// Montant total = prix par personne multiplié par le nombre de places (RG05).
    /// </summary>
    public static decimal CalculerMontant(decimal prixParPersonne, int nombrePlaces)
        => prixParPersonne * nombrePlaces;

    /// <summary>
    /// Charge le voyage demandé, garde les départs futurs et sélectionne le plus proche.
    /// </summary>
    private async Task ChargerAsync()
    {
        MessageErreur = string.Empty;
        try
        {
            EstOccupe = true;
            Voyage? voyage = await _voyages.ObtenirParIdAsync(VoyageId);
            if (voyage is null)
            {
                MessageErreur = "Ce voyage est introuvable.";
                return;
            }

            DateTime maintenant = _maintenant();
            DepartsFuturs.Clear();
            foreach (DepartVoyage d in voyage.Departs.Where(d => d.EstFutur(maintenant)).OrderBy(d => d.Date))
                DepartsFuturs.Add(d);

            Voyage = voyage;
            QuantiteTexte = "1";
            DepartSelectionne = voyage.ProchainDepartFutur(maintenant);   // départ futur le plus proche
            OnPropertyChanged(nameof(AucunDepartFutur));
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
    /// Le bouton Réserver est actif seulement si un voyage et un départ non complet sont choisis.
    /// </summary>
    private bool PeutReserver() => Voyage is not null && DepartSelectionne is { EstComplet: false };

    /// <summary>
    /// Valide la demande, crée la réservation, retire les places et enregistre les deux fichiers.
    /// En cas d'erreur, les places sont restaurées.
    /// </summary>
    private async Task ReserverAsync()
    {
        MessageErreur = string.Empty;

        // Étape 1 : on valide avant de modifier quoi que ce soit.
        string? erreur = Valider(out int quantite);
        if (erreur is not null)
        {
            MessageErreur = erreur;
            return;
        }

        Voyage voyage = Voyage!;
        DepartVoyage depart = DepartSelectionne!;
        Utilisateur utilisateur = _session.UtilisateurCourant!;
        // On garde l'ancien nombre de places pour pouvoir revenir en arrière.
        int placesAvant = depart.PlacesDisponibles;
        bool voyagesEnregistres = false;

        try
        {
            EstOccupe = true;
            // Étape 2 : on charge les réservations et on ajoute la nouvelle.
            List<Reservation> reservations = await _reservations.ChargerAsync();
            reservations.Add(new Reservation
            {
                Id = ProchainId(reservations),
                UtilisateurId = utilisateur.Id,
                VoyageId = voyage.Id,
                Destination = voyage.Destination,
                DateDepart = depart.Date,
                NombrePlaces = quantite,
                MontantTotal = CalculerMontant(voyage.PrixParPersonne, quantite),   // RG05
                Statut = StatutReservation.Confirmee,
                DateReservation = _maintenant()
            });

            depart.PlacesDisponibles = placesAvant - quantite;   // RG06

            // Les deux fichiers sont enregistrés après la réservation.
            await _voyages.EnregistrerAsync(await _voyages.ChargerAsync());
            voyagesEnregistres = true;
            await _reservations.EnregistrerAsync(reservations);

            await _dialogue.AfficherMessageAsync("Réservation confirmée",
                $"{quantite} place(s) réservée(s) pour {voyage.Destination} le {depart.Date:yyyy-MM-dd}.");
        }
        catch (DonneesXmlException ex)
        {
            // On annule le changement en mémoire pour garder les données cohérentes.
            depart.PlacesDisponibles = placesAvant;
            if (voyagesEnregistres)
            {
                try { await _voyages.EnregistrerAsync(await _voyages.ChargerAsync()); }
                catch (DonneesXmlException) { /* message principal déjà prêt */ }
            }
            MessageErreur = ex.Message;   // RG10
        }
        finally
        {
            EstOccupe = false;
        }
    }

    /// <summary>
    /// Vérifie la connexion, le départ et la quantité (RG03, RG04). Retourne le message d'erreur, ou null si tout est valide.
    /// </summary>
    private string? Valider(out int quantite)
    {
        quantite = 0;

        if (!_session.EstConnecte)
            return "Vous devez être connecté pour réserver.";

        if (Voyage is null)
            return "Aucun voyage sélectionné.";

        if (DepartSelectionne is null || !DepartSelectionne.EstFutur(_maintenant()))
            return "Choisissez un départ à venir.";

        if (!TryLireQuantite(out quantite))
            return "Le nombre de places doit être un entier strictement positif.";

        if (quantite > DepartSelectionne.PlacesDisponibles)
            return $"Il ne reste que {DepartSelectionne.PlacesDisponibles} place(s) pour ce départ.";

        return null;
    }

    /// <summary>
    /// Convertit le texte saisi en quantité. Retourne false si ce n'est pas un entier strictement positif.
    /// </summary>
    private bool TryLireQuantite(out int quantite)
        => int.TryParse(QuantiteTexte?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out quantite)
           && quantite > 0;

    /// <summary>
    /// Génère un identifiant unique : R suivi du plus grand numéro existant plus un.
    /// </summary>
    internal static string ProchainId(IEnumerable<Reservation> existantes)
    {
        int max = existantes
            .Select(r => r.Id.Length > 1 && int.TryParse(r.Id.AsSpan(1), out int n) ? n : 0)
            .DefaultIfEmpty(0)
            .Max();
        return $"R{max + 1:D3}";
    }

    /// <summary>
    /// Réagit à un changement de prix du voyage pour recalculer le montant.
    /// </summary>
    private void VoyageModifie(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Voyage.PrixParPersonne)) NotifierMontant();
    }

    /// <summary>
    /// Réagit à un changement du nombre de places du départ sélectionné.
    /// </summary>
    private void DepartModifie(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DepartVoyage.PlacesDisponibles)) NotifierDisponibilites();
    }

    /// <summary>
    /// Demande à la vue de rafraîchir le montant total.
    /// </summary>
    private void NotifierMontant()
    {
        OnPropertyChanged(nameof(MontantTotal));
        OnPropertyChanged(nameof(MontantTotalAffiche));
    }

    /// <summary>
    /// Rafraîchit les places affichées et l'état du bouton Réserver.
    /// </summary>
    private void NotifierDisponibilites()
    {
        OnPropertyChanged(nameof(PlacesDisponibles));
        OnPropertyChanged(nameof(AucunePlaceDisponible));
        ReserverCommand.NotifierCanExecuteChanged();
    }
}
