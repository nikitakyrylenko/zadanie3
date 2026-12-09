using System.Windows.Input;

namespace MiniHelpDesk.ViewModels;

/*
klasa: RelayCommand

opis:
Prosta implementacja ICommand wywołująca przekazaną akcję. Pozwala wiązać przyciski z metodami ViewModelu.

pola / właściwości:
CanExecuteChanged, EventHandler?, zdarzenie zmiany możliwości wykonania komendy
*/
public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Func<object?, bool>? _canExecute;

    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Action execute, Func<bool>? canExecute = null)
        : this(_ => execute(), canExecute is null ? null : _ => canExecute()) { }

    public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    /*
    funkcja: CanExecute

    opis:
    Sprawdza, czy komenda może zostać wykonana.

    parametry:
    parameter, object?, parametr komendy

    zwraca:
    bool, true jeśli komenda może zostać wykonana
    */
    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    /*
    funkcja: Execute

    opis:
    Wykonuje akcję przypisaną do komendy.

    parametry:
    parameter, object?, parametr komendy (np. zgłoszenie z listy)

    zwraca:
    void, nic nie zwraca
    */
    public void Execute(object? parameter) => _execute(parameter);

    /*
    funkcja: RaiseCanExecuteChanged

    opis:
    Zgłasza zmianę możliwości wykonania komendy.

    parametry:
    brak

    zwraca:
    void, nic nie zwraca
    */
    public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
