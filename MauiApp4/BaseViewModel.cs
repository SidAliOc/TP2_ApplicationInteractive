using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace GestionVoyages.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged(
    [CallerMemberName] string? nomPropriete = null)
    {
        PropertyChanged?.Invoke(
        this,
        new PropertyChangedEventArgs(nomPropriete));
    }
    protected bool ModifierPropriete<T>(ref T champ, T nouvelleValeur,
    [CallerMemberName] string? nomPropriete = null)
    {
        if (EqualityComparer<T>.Default.Equals(
        champ,
        nouvelleValeur))
        {
            return false;
        }
        champ = nouvelleValeur;
        OnPropertyChanged(nomPropriete);
        return true;
    }
}