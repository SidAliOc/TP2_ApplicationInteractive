using System.Windows.Input;

namespace AgenceTouristique.ViewModeles;

/// <summary>Commande synchrone (ICommand) avec CanExecute optionnel et paramètre optionnel.</summary>
public class Commande : ICommand
{
    private readonly Action<object?> _action;
    private readonly Func<object?, bool>? _peutExecuter;

    public Commande(Action action, Func<bool>? peutExecuter = null)
        : this(_ => (action ?? throw new ArgumentNullException(nameof(action)))(),
               peutExecuter is null ? null : _ => peutExecuter())
    { }

    public Commande(Action<object?> action, Func<object?, bool>? peutExecuter = null)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
        _peutExecuter = peutExecuter;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => _peutExecuter?.Invoke(parameter) ?? true;

    public void Execute(object? parameter)
    {
        if (CanExecute(parameter)) _action(parameter);
    }

    /// <summary>À appeler quand l'état dont dépend CanExecute change.</summary>
    public void NotifierCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
