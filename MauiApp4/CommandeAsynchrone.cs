using System.Windows.Input;
namespace GestionVoyages.ViewModels;

public class CommandeAsynchrone : ICommand
{
    private readonly Func<Task> _action;
    private bool _estEnExecution;
    public CommandeAsynchrone(Func<Task> action)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
    }
    public bool CanExecute(object? parameter)
    {
        return !_estEnExecution;
    }
    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter)) return;
        try
        {
            _estEnExecution = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            await _action();
        }
        finally
        {
            _estEnExecution = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public event EventHandler? CanExecuteChanged;
}