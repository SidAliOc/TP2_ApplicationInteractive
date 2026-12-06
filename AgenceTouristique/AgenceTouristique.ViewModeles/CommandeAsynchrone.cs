using System.Windows.Input;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Commande asynchrone : refuse un second déclenchement tant que la première exécution n'est pas terminée.
/// Les erreurs prévisibles doivent être capturées dans le ViewModel (MessageErreur).
/// </summary>
public class CommandeAsynchrone : ICommand
{
    private readonly Func<object?, Task> _action;
    private readonly Func<object?, bool>? _peutExecuter;
    private bool _estEnExecution;

    public CommandeAsynchrone(Func<Task> action, Func<bool>? peutExecuter = null)
        : this(_ => (action ?? throw new ArgumentNullException(nameof(action)))(),
               peutExecuter is null ? null : _ => peutExecuter())
    { }

    public CommandeAsynchrone(Func<object?, Task> action, Func<object?, bool>? peutExecuter = null)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
        _peutExecuter = peutExecuter;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
        => !_estEnExecution && (_peutExecuter?.Invoke(parameter) ?? true);

    // async void autorisé ici : c'est l'implémentation imposée par ICommand.Execute.
    public async void Execute(object? parameter) => await ExecuterAsync(parameter);

    /// <summary>Version awaitable, utile pour les tests unitaires.</summary>
    public async Task ExecuterAsync(object? parameter = null)
    {
        if (!CanExecute(parameter)) return;
        try
        {
            _estEnExecution = true;
            NotifierCanExecuteChanged();
            await _action(parameter);
        }
        finally
        {
            _estEnExecution = false;
            NotifierCanExecuteChanged();
        }
    }

    public void NotifierCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
