namespace MiniHelpDesk.CQRS;

/*
klasa: ICommand

opis:
Znacznik komendy zmieniającej dane. Parametr typu określa typ wyniku obsługi komendy.

pola / właściwości:
brak
*/
public interface ICommand<TResult> { }

/*
klasa: ICommandHandler

opis:
Interfejs handlera obsługującego jeden typ komendy.

pola / właściwości:
brak
*/
public interface ICommandHandler<TCommand, TResult> where TCommand : ICommand<TResult>
{
    /*
    funkcja: Handle

    opis:
    Wykonuje komendę i zwraca jej wynik.

    parametry:
    command, TCommand, komenda do wykonania

    zwraca:
    TResult, wynik obsługi komendy
    */
    TResult Handle(TCommand command);
}

/*
klasa: CommandBus

opis:
Prosty Command Bus. Przekazuje komendy do przypisanych handlerów, oddzielając wywołanie od logiki zapisu.

pola / właściwości:
_handlers, Dictionary<Type, object>, mapa typów komend na ich handlery
*/
public class CommandBus
{
    private readonly Dictionary<Type, object> _handlers = new();

    /*
    funkcja: Register

    opis:
    Rejestruje handler dla danego typu komendy (nowy handler zastępuje poprzedni).

    parametry:
    handler, ICommandHandler<TCommand, TResult>, handler obsługujący komendę

    zwraca:
    void, nic nie zwraca
    */
    public void Register<TCommand, TResult>(ICommandHandler<TCommand, TResult> handler)
        where TCommand : ICommand<TResult> => _handlers[typeof(TCommand)] = handler;

    /*
    funkcja: Send

    opis:
    Wysyła komendę do właściwego handlera i zwraca jego wynik. Gdy handler nie jest zarejestrowany, zgłasza InvalidOperationException.

    parametry:
    command, TCommand, komenda do wykonania

    zwraca:
    TResult, wynik obsługi komendy
    */
    public TResult Send<TCommand, TResult>(TCommand command) where TCommand : ICommand<TResult>
    {
        if (!_handlers.TryGetValue(typeof(TCommand), out var handler))
            throw new InvalidOperationException($"Brak handlera dla {typeof(TCommand).Name}.");
        return ((ICommandHandler<TCommand, TResult>)handler).Handle(command);
    }
}
