using MiniHelpDesk.Models;

namespace MiniHelpDesk.CQRS;

/*
klasa: AddTicketCommand

opis:
Komenda dodania nowego zgłoszenia (status ustawia handler na Nowe).

pola / właściwości:
Name, string, nazwa zgłoszenia
Description, string, opis problemu
Priority, string, wybrany priorytet
*/
public record AddTicketCommand(string Name, string Description, string Priority) : ICommand<Ticket>;

/*
klasa: DeleteTicketCommand

opis:
Komenda usunięcia zgłoszenia.

pola / właściwości:
Id, Guid, identyfikator usuwanego zgłoszenia
*/
public record DeleteTicketCommand(Guid Id) : ICommand<bool>;

/*
klasa: ChangeTicketStatusCommand

opis:
Komenda zmiany statusu zgłoszenia.

pola / właściwości:
Id, Guid, identyfikator zgłoszenia
Status, string, nowy status (Nowe / W trakcie / Zamknięte)
*/
public record ChangeTicketStatusCommand(Guid Id, string Status) : ICommand<bool>;

/*
klasa: EditTicketCommand

opis:
Komenda edycji nazwy, opisu i priorytetu istniejącego zgłoszenia.

pola / właściwości:
Id, Guid, identyfikator edytowanego zgłoszenia
Name, string, nowa nazwa
Description, string, nowy opis
Priority, string, nowy priorytet
*/
public record EditTicketCommand(Guid Id, string Name, string Description, string Priority) : ICommand<bool>;
