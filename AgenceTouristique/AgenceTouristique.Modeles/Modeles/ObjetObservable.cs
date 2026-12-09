using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgenceTouristique.Modeles.Modeles;

/// <summary>
/// Classe de base des modèles. Elle implémente INotifyPropertyChanged afin de prévenir la vue quand une valeur change.
/// Elle évite de répéter ce code dans chaque modèle, sans dépendre de MAUI.
/// </summary>
public abstract class ObjetObservable : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>
    /// Déclenche l'événement PropertyChanged pour la propriété indiquée.
    /// Grâce à CallerMemberName, le nom est rempli automatiquement quand on l'omet.
    /// </summary>
    protected void OnPropertyChanged([CallerMemberName] string? nomPropriete = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nomPropriete));

    /// <summary>
    /// Change la valeur d'un champ seulement si elle est différente, puis prévient la vue.
    /// Retourne true si la valeur a changé, false sinon.
    /// </summary>
    protected bool Modifier<T>(ref T champ, T valeur, [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(champ, valeur)) return false;
        champ = valeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }
}
