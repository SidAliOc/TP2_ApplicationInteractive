using System.Windows.Input;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Implémentation de ICommand pour les actions immédiates (synchrones) liées aux boutons.
/// </summary>
public class Commande : ICommand
{
    private readonly Action<object?> _action;
    private readonly Func<object?, bool>? _peutExecuter;

    /// <summary>
    /// Construit la commande à partir de l'action à exécuter et, au besoin, d'une condition d'activation (avec ou sans paramètre).
    /// </summary>
    public Commande(Action action, Func<bool>? peutExecuter = null)
        : this(_ => (action ?? throw new ArgumentNullException(nameof(action)))(),
               peutExecuter is null ? null : _ => peutExecuter())
    { }

    /// <summary>
    /// Construit la commande à partir de l'action à exécuter et, au besoin, d'une condition d'activation (avec ou sans paramètre).
    /// </summary>
    public Commande(Action<object?> action, Func<object?, bool>? peutExecuter = null)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
        _peutExecuter = peutExecuter;
    }

    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Indique si la commande est permise. La vue désactive le bouton sinon.
    /// </summary>
    public bool CanExecute(object? parameter) => _peutExecuter?.Invoke(parameter) ?? true;

    /// <summary>
    /// Exécute l'action seulement si CanExecute l'autorise.
    /// </summary>
    public void Execute(object? parameter)
    {
        if (CanExecute(parameter)) _action(parameter);
    }

    /// <summary>
    /// Demande à la vue de réévaluer si le bouton doit être actif.
    /// </summary>
    public void NotifierCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
