using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.CQRS;

/*
klasa: TicketValidationException

opis:
Wyjątek zgłaszany, gdy dane zgłoszenia nie przechodzą walidacji.

pola / właściwości:
Errors, Dictionary<string, string>, błędy walidacji przypisane do nazw pól
*/
public class TicketValidationException : Exception
{
    public Dictionary<string, string> Errors { get; }

    public TicketValidationException(Dictionary<string, string> errors)
        : base("Dane zgłoszenia są niepoprawne.") => Errors = errors;
}

/*
klasa: AddTicketHandler

opis:
Waliduje i dodaje nowe zgłoszenie do repozytorium.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
_validator, TicketValidator, walidator danych zgłoszenia
*/
public class AddTicketHandler : ICommandHandler<AddTicketCommand, Ticket>
{
    private readonly ITicketRepository _repository;
    private readonly TicketValidator _validator;

    public AddTicketHandler(ITicketRepository repository, TicketValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    /*
    funkcja: Handle

    opis:
    Tworzy zgłoszenie ze statusem Nowe, sprawdza dane i zapisuje je w repozytorium.
    Przy błędnych danych zgłasza TicketValidationException i nic nie zapisuje.

    parametry:
    command, AddTicketCommand, dane nowego zgłoszenia

    zwraca:
    Ticket, utworzone zgłoszenie
    */
    public Ticket Handle(AddTicketCommand command)
    {
        var ticket = new Ticket
        {
            Name = (command.Name ?? "").Trim(),
            Description = (command.Description ?? "").Trim(),
            Priority = command.Priority ?? "",
            Status = "Nowe"
        };
        var errors = _validator.Validate(ticket);
        if (errors.Count > 0) throw new TicketValidationException(errors);
        _repository.Add(ticket);
        return ticket;
    }
}

/*
klasa: DeleteTicketHandler

opis:
Usuwa zgłoszenie z repozytorium.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public class DeleteTicketHandler : ICommandHandler<DeleteTicketCommand, bool>
{
    private readonly ITicketRepository _repository;

    public DeleteTicketHandler(ITicketRepository repository) => _repository = repository;

    /*
    funkcja: Handle

    opis:
    Usuwa zgłoszenie o podanym identyfikatorze.

    parametry:
    command, DeleteTicketCommand, komenda z identyfikatorem zgłoszenia

    zwraca:
    bool, true jeśli zgłoszenie zostało usunięte, false jeśli nie istniało
    */
    public bool Handle(DeleteTicketCommand command) => _repository.Delete(command.Id);
}

/*
klasa: ChangeTicketStatusHandler

opis:
Zmienia status istniejącego zgłoszenia. Zmiana właściwości Status powiadamia widok przez INotifyPropertyChanged.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
Statuses, string[], dozwolone statusy
*/
public class ChangeTicketStatusHandler : ICommandHandler<ChangeTicketStatusCommand, bool>
{
    private readonly ITicketRepository _repository;
    private static readonly string[] Statuses = { "Nowe", "W trakcie", "Zamknięte" };

    public ChangeTicketStatusHandler(ITicketRepository repository) => _repository = repository;

    /*
    funkcja: Handle

    opis:
    Ustawia nowy status zgłoszenia, jeśli status jest dozwolony, a zgłoszenie istnieje.

    parametry:
    command, ChangeTicketStatusCommand, identyfikator zgłoszenia i nowy status

    zwraca:
    bool, true jeśli status został zmieniony, false przy błędnym statusie lub braku zgłoszenia
    */
    public bool Handle(ChangeTicketStatusCommand command)
    {
        if (!Statuses.Contains(command.Status)) return false;
        var ticket = _repository.GetById(command.Id);
        if (ticket is null) return false;
        ticket.Status = command.Status;
        return true;
    }
}

/*
klasa: EditTicketHandler

opis:
Waliduje i zapisuje zmiany nazwy, opisu i priorytetu istniejącego zgłoszenia.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
_validator, TicketValidator, walidator danych zgłoszenia
*/
public class EditTicketHandler : ICommandHandler<EditTicketCommand, bool>
{
    private readonly ITicketRepository _repository;
    private readonly TicketValidator _validator;

    public EditTicketHandler(ITicketRepository repository, TicketValidator validator)
    {
        _repository = repository;
        _validator = validator;
    }

    /*
    funkcja: Handle

    opis:
    Sprawdza nowe dane na kopii zgłoszenia i dopiero po poprawnej walidacji zapisuje je w oryginale.
    Przy błędnych danych zgłasza TicketValidationException i nie zmienia zgłoszenia.

    parametry:
    command, EditTicketCommand, identyfikator zgłoszenia i nowe dane

    zwraca:
    bool, true jeśli zgłoszenie zostało zmienione, false jeśli nie istnieje
    */
    public bool Handle(EditTicketCommand command)
    {
        var existing = _repository.GetById(command.Id);
        if (existing is null) return false;

        var edited = existing.Clone();
        edited.Name = (command.Name ?? "").Trim();
        edited.Description = (command.Description ?? "").Trim();
        edited.Priority = command.Priority ?? "";

        var errors = _validator.Validate(edited);
        if (errors.Count > 0) throw new TicketValidationException(errors);

        existing.Name = edited.Name;
        existing.Description = edited.Description;
        existing.Priority = edited.Priority;
        return true;
    }
}
