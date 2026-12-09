using System.Windows.Input;

namespace AgenceTouristique.ViewModeles;

/// <summary>
/// Implémentation de ICommand pour les actions asynchrones. Elle empêche le double clic pendant l'exécution.
/// </summary>
public class CommandeAsynchrone : ICommand
{
    private readonly Func<object?, Task> _action;
    private readonly Func<object?, bool>? _peutExecuter;
    private bool _estEnExecution;

    /// <summary>
    /// Construit la commande à partir de la tâche à exécuter et, au besoin, d'une condition d'activation (avec ou sans paramètre).
    /// </summary>
    public CommandeAsynchrone(Func<Task> action, Func<bool>? peutExecuter = null)
        : this(_ => (action ?? throw new ArgumentNullException(nameof(action)))(),
               peutExecuter is null ? null : _ => peutExecuter())
    { }

    /// <summary>
    /// Construit la commande à partir de la tâche à exécuter et, au besoin, d'une condition d'activation (avec ou sans paramètre).
    /// </summary>
    public CommandeAsynchrone(Func<object?, Task> action, Func<object?, bool>? peutExecuter = null)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
        _peutExecuter = peutExecuter;
    }

    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Faux si la commande est déjà en cours ou si la condition fournie la refuse.
    /// </summary>
    public bool CanExecute(object? parameter)
        => !_estEnExecution && (_peutExecuter?.Invoke(parameter) ?? true);

    // async void autorisé ici : c'est l'implémentation imposée par ICommand.Execute.
    /// <summary>
    /// Point d'entrée appelé par la vue. Il délègue à ExecuterAsync.
    /// </summary>
    public async void Execute(object? parameter) => await ExecuterAsync(parameter);

    /// <summary>
    /// Exécute la tâche en bloquant les nouveaux appels. Le bloc finally réactive toujours la commande, même après une erreur.
    /// </summary>
    public async Task ExecuterAsync(object? parameter = null)
    {
        if (!CanExecute(parameter)) return;
        try
        {
            // On verrouille la commande pendant l'exécution.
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

    /// <summary>
    /// Demande à la vue de réévaluer l'état du bouton.
    /// </summary>
    public void NotifierCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
