using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgenceTouristique.ViewModeles;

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

    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));

    protected bool ModifierPropriete<T>(ref T champ, T nouvelleValeur,
        [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, nouvelleValeur)) return false;
        champ = nouvelleValeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }
}
