namespace AgenceTouristique.Modeles.Modeles;

/// <summary>
/// Réservation faite par un utilisateur pour un départ précis d'un voyage (places, montant, statut).
/// </summary>
public class Reservation : ObjetObservable
{
    private string _id = string.Empty;
    private string _utilisateurId = string.Empty;
    private string _voyageId = string.Empty;
    private DateTime _dateDepart;
    private int _nombrePlaces;
    private decimal _montantTotal;
    private StatutReservation _statut = StatutReservation.Confirmee;
    private DateTime _dateReservation;
    private string _destination = string.Empty;

    public string Id { get => _id; set => Modifier(ref _id, value); }
    public string UtilisateurId { get => _utilisateurId; set => Modifier(ref _utilisateurId, value); }
    public string VoyageId { get => _voyageId; set => Modifier(ref _voyageId, value); }
    public DateTime DateDepart { get => _dateDepart; set => Modifier(ref _dateDepart, value.Date); }
    public int NombrePlaces { get => _nombrePlaces; set => Modifier(ref _nombrePlaces, value); }
    public decimal MontantTotal { get => _montantTotal; set => Modifier(ref _montantTotal, value); }
    public DateTime DateReservation { get => _dateReservation; set => Modifier(ref _dateReservation, value); }

    public StatutReservation Statut
    {
        get => _statut;
        set { if (Modifier(ref _statut, value)) OnPropertyChanged(nameof(StatutAffiche)); }
    }

    /// <summary>
    /// Destination du voyage, pour l'affichage seulement.
    /// Non persistée : le ViewModel la renseigne à partir du voyage.
    /// </summary>
    public string Destination { get => _destination; set => Modifier(ref _destination, value); }

    public string StatutAffiche => Statut switch
    {
        StatutReservation.Confirmee => "Confirmée",
        StatutReservation.Annulee => "Annulée",
        _ => "En attente"
    };

    /// <summary>
    /// Une réservation peut être annulée seulement si elle est confirmée et que le départ est à venir (RG08, RG09).
    /// </summary>
    public bool EstAnnulable(DateTime maintenant)
        => Statut == StatutReservation.Confirmee && DateDepart.Date > maintenant.Date;
}
