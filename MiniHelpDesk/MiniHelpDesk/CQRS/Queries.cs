using MiniHelpDesk.Data;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.CQRS;

/*
klasa: GetTicketsQuery

opis:
Reprezentuje zapytanie odczytujące wszystkie zgłoszenia.

pola / właściwości:
brak
*/
public sealed class GetTicketsQuery { }

/*
klasa: TicketQueryHandler

opis:
Obsługuje zapytania o zgłoszenia, nie modyfikując danych (strona Query w CQRS).

pola / właściwości:
_repository, ITicketRepository, źródło danych zgłoszeń
*/
public class TicketQueryHandler
{
    private readonly ITicketRepository _repository;

    public TicketQueryHandler(ITicketRepository repository) => _repository = repository;

    /*
    funkcja: Handle

    opis:
    Pobiera wszystkie zgłoszenia z repozytorium.

    parametry:
    query, GetTicketsQuery, zapytanie o listę zgłoszeń

    zwraca:
    IReadOnlyList<Ticket>, lista zgłoszeń
    */
    public IReadOnlyList<Ticket> Handle(GetTicketsQuery query) => _repository.GetAll();
}
