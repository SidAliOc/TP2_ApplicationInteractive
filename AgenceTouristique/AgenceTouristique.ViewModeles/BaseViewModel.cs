using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Classe de base de tous les ViewModels : notification à la vue, état occupé et message d'erreur.
/// </summary>
public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _estOccupe;
    private string _messageErreur = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Vrai pendant une opération asynchrone : empêche le double déclenchement.</summary>
    public bool EstOccupe
    {
        get => _estOccupe;
        set
        {
            if (ModifierPropriete(ref _estOccupe, value))
                OnPropertyChanged(nameof(EstDisponible));
        }
    }

    public bool EstDisponible => !EstOccupe;

    /// <summary>Message d'erreur lié à la vue (vide = aucune erreur).</summary>
    public string MessageErreur
    {
        get => _messageErreur;
        set
        {
            if (ModifierPropriete(ref _messageErreur, value))
                OnPropertyChanged(nameof(ADesErreurs));
        }
    }

    public bool ADesErreurs => !string.IsNullOrEmpty(MessageErreur);

    /// <summary>
    /// Prévient la vue qu'une propriété a changé pour qu'elle relise sa valeur.
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));

    /// <summary>
    /// Affecte la nouvelle valeur seulement si elle diffère, puis notifie la vue. Retourne true s'il y a eu un changement.
    /// </summary>
    protected bool ModifierPropriete<T>(ref T champ, T nouvelleValeur,
        [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, nouvelleValeur)) return false;
        champ = nouvelleValeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }
}
