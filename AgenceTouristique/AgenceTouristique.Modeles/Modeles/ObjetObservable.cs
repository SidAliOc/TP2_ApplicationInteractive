using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgenceTouristique.Modeles.Modeles;

/// <summary>
/// Classe de base des modèles modifiables : implémente INotifyPropertyChanged
/// (le projet Modèles ne référence pas MAUI).
/// </summary>
public abstract class ObjetObservable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));

    protected bool Modifier<T>(ref T champ, T valeur, [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, valeur)) return false;
        champ = valeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }
}
