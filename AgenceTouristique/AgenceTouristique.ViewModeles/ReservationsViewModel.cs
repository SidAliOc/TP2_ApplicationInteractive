using System.Collections.ObjectModel;
using AgenceTouristique.Modeles.Modeles;
using AgenceTouristique.Modeles.Services;
using AgenceTouristique.Modeles.Xml;
using AgenceTouristique.ViewModeles.Services;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Logique de la page Mes réservations : affichage et annulation.
/// </summary>
public class ReservationsViewModel : BaseViewModel
{
    private readonly IReservationService _reservations;
    private readonly IVoyageService _voyages;
    private readonly ISessionService _session;
    private readonly IDialogueService _dialogue;
    private readonly Func<DateTime> _maintenant;

    /// <summary>
    /// Reçoit les services et crée les commandes. Le paramètre maintenant sert aux tests.
    /// </summary>
    /// <param name="maintenant">Horloge injectable pour les tests (par défaut : DateTime.Now).</param>
    public ReservationsViewModel(IReservationService reservations, IVoyageService voyages,
        ISessionService session, IDialogueService dialogue, Func<DateTime>? maintenant = null)
    {
        _reservations = reservations;
        _voyages = voyages;
        _session = session;
        _dialogue = dialogue;
        _maintenant = maintenant ?? (() => DateTime.Now);

        ChargerCommand = new CommandeAsynchrone(ChargerAsync);
        // Le paramètre (la réservation de la ligne) décide si le bouton est actif : RG08 et RG09.
        AnnulerReservationCommand = new CommandeAsynchrone(AnnulerReservationAsync, PeutAnnuler);
    }

    /// <summary>Réservations de l'utilisateur connecté seulement (les plus récentes d'abord).</summary>
    public ObservableCollection<Reservation> Reservations { get; } = new();

    public bool AucuneReservation => Reservations.Count == 0;

    public CommandeAsynchrone ChargerCommand { get; }
    public CommandeAsynchrone AnnulerReservationCommand { get; }

    /// <summary>
    /// Active le bouton d'une ligne seulement si cette réservation est annulable.
    /// </summary>
    private bool PeutAnnuler(object? parametre)
        => parametre is Reservation r && r.EstAnnulable(_maintenant());

    /// <summary>
    /// Charge les réservations de l'utilisateur connecté, ajoute la destination et trie les plus récentes d'abord.
    /// </summary>
    private async Task ChargerAsync()
    {
        MessageErreur = string.Empty;

        if (!_session.EstConnecte)
        {
            Reservations.Clear();
            OnPropertyChanged(nameof(AucuneReservation));
            MessageErreur = "Vous devez être connecté pour consulter vos réservations.";
            return;
        }

        try
        {
            EstOccupe = true;
            List<Reservation> miennes = await _reservations.ObtenirParUtilisateurAsync(_session.UtilisateurCourant!.Id);
            List<Voyage> voyages = await _voyages.ChargerAsync();

            // La destination n'est pas dans reservations.xml : on la retrouve à partir du voyage.
            foreach (Reservation r in miennes)
                r.Destination = voyages.FirstOrDefault(v => v.Id == r.VoyageId)?.Destination ?? $"Voyage {r.VoyageId}";

            Reservations.Clear();
            foreach (Reservation r in miennes.OrderByDescending(r => r.DateReservation).ThenByDescending(r => r.Id))
                Reservations.Add(r);

            OnPropertyChanged(nameof(AucuneReservation));
            AnnulerReservationCommand.NotifierCanExecuteChanged();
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
    /// Vérifie le propriétaire et les règles, demande confirmation, remet les places (RG07) et enregistre.
    /// En cas d'erreur, l'état précédent est restauré.
    /// </summary>
    private async Task AnnulerReservationAsync(object? parametre)
    {
        if (parametre is not Reservation affichee) return;
        MessageErreur = string.Empty;

        if (!_session.EstConnecte || affichee.UtilisateurId != _session.UtilisateurCourant!.Id)
        {
            MessageErreur = "Vous ne pouvez annuler que vos propres réservations.";
            return;
        }

        string? refus = VerifierAnnulation(affichee);
        if (refus is not null)
        {
            MessageErreur = refus;
            return;
        }

        // On demande une confirmation avant toute modification.
        bool confirme = await _dialogue.ConfirmerAsync("Annuler la réservation",
            $"Annuler {affichee.NombrePlaces} place(s) pour {affichee.Destination} le {affichee.DateDepart:yyyy-MM-dd} ?",
            "Annuler la réservation", "Garder");
        if (!confirme) return;

        // Valeurs mémorisées pour restaurer l'état si l'enregistrement échoue.
        List<Voyage>? voyages = null;
        DepartVoyage? depart = null;
        Reservation? cible = null;
        int placesAvant = 0;
        StatutReservation statutAvant = affichee.Statut;
        bool voyagesEnregistres = false;

        try
        {
            EstOccupe = true;
            List<Reservation> toutes = await _reservations.ChargerAsync();
            cible = toutes.FirstOrDefault(r => r.Id == affichee.Id) ?? affichee;

            // Le statut peut avoir changé depuis l'affichage : on revérifie sur la donnée chargée.
            refus = VerifierAnnulation(cible);
            if (refus is not null)
            {
                MessageErreur = refus;
                return;
            }

            voyages = await _voyages.ChargerAsync();
            // On retrouve le départ exact : même voyage et même date.
            depart = voyages.FirstOrDefault(v => v.Id == cible.VoyageId)
                           ?.Departs.FirstOrDefault(d => d.Date.Date == cible.DateDepart.Date);
            if (depart is null)
            {
                MessageErreur = "Le départ de cette réservation est introuvable : annulation impossible.";
                return;
            }

            placesAvant = depart.PlacesDisponibles;
            depart.PlacesDisponibles = placesAvant + cible.NombrePlaces;   // RG07 : exactement les places réservées
            cible.Statut = StatutReservation.Annulee;
            affichee.Statut = StatutReservation.Annulee;

            await _voyages.EnregistrerAsync(voyages);
            voyagesEnregistres = true;
            await _reservations.EnregistrerAsync(toutes);

            await _dialogue.AfficherMessageAsync("Réservation annulée",
                $"{cible.NombrePlaces} place(s) remise(s) pour {affichee.Destination} le {cible.DateDepart:yyyy-MM-dd}.");
        }
        catch (DonneesXmlException ex)
        {
            // On annule les changements en mémoire pour garder les données cohérentes.
            if (depart is not null) depart.PlacesDisponibles = placesAvant;
            if (cible is not null) cible.Statut = statutAvant;
            affichee.Statut = statutAvant;
            if (voyagesEnregistres && voyages is not null)
            {
                try { await _voyages.EnregistrerAsync(voyages); }
                catch (DonneesXmlException) { /* message principal déjà prêt */ }
            }
            MessageErreur = ex.Message;   // RG10
        }
        finally
        {
            EstOccupe = false;
            AnnulerReservationCommand.NotifierCanExecuteChanged();
        }
    }

    /// <summary>
    /// Retourne la raison du refus (RG08, RG09), ou null si l'annulation est permise.
    /// </summary>
    private string? VerifierAnnulation(Reservation r)
    {
        if (r.Statut == StatutReservation.Annulee)
            return "Cette réservation est déjà annulée.";                                   // RG08
        if (r.Statut != StatutReservation.Confirmee)
            return "Seule une réservation confirmée peut être annulée.";
        if (!r.EstAnnulable(_maintenant()))
            return "Une réservation dont le départ est passé ne peut pas être annulée.";    // RG09
        return null;
    }
}
