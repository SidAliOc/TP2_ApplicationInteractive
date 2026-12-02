using System.Windows.Input;
namespace GestionVoyages.ViewModels;

public class Commande : ICommand
{
    private readonly Action _action;
    public Commande(Action action)
    {
        _action = action ?? throw new ArgumentNullException(nameof(action));
    }
    public bool CanExecute(object? parameter)
    {
        return true;
    }
    public void Execute(object? parameter)
    {
        _action();
    }
    public event EventHandler? CanExecuteChanged;
}