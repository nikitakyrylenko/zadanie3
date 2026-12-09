using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
klasa: InMemoryTicketRepository

opis:
Przechowuje zgłoszenia w pamięci aplikacji i udostępnia podstawowe operacje CRUD.

pola / właściwości:
_tickets, List<Ticket>, lista zgłoszeń przechowywana w pamięci
*/
public class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new();

    /*
    funkcja: GetAll

    opis:
    Zwraca kopię listy wszystkich zgłoszeń (te same obiekty Ticket).

    parametry:
    brak

    zwraca:
    IReadOnlyList<Ticket>, lista zgłoszeń
    */
    public IReadOnlyList<Ticket> GetAll() => _tickets.ToList();

    /*
    funkcja: GetById

    opis:
    Wyszukuje zgłoszenie na podstawie identyfikatora.

    parametry:
    id, Guid, identyfikator szukanego zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    public Ticket? GetById(Guid id) => _tickets.FirstOrDefault(t => t.Id == id);

    /*
    funkcja: Add

    opis:
    Dodaje zgłoszenie do listy w pamięci.

    parametry:
    ticket, Ticket, zgłoszenie do dodania

    zwraca:
    void, nic nie zwraca
    */
    public void Add(Ticket ticket) => _tickets.Add(ticket);

    /*
    funkcja: Delete

    opis:
    Usuwa zgłoszenie o podanym identyfikatorze.

    parametry:
    id, Guid, identyfikator zgłoszenia do usunięcia

    zwraca:
    bool, true jeśli zgłoszenie zostało znalezione i usunięte
    */
    public bool Delete(Guid id)
    {
        var ticket = GetById(id);
        return ticket is not null && _tickets.Remove(ticket);
    }

    /*
    funkcja: Update

    opis:
    Zastępuje zapisane zgłoszenie o tym samym identyfikatorze.

    parametry:
    ticket, Ticket, zgłoszenie z nowymi danymi

    zwraca:
    bool, true jeśli zgłoszenie istniało i zostało zastąpione
    */
    public bool Update(Ticket ticket)
    {
        var index = _tickets.FindIndex(t => t.Id == ticket.Id);
        if (index < 0) return false;
        _tickets[index] = ticket;
        return true;
    }
}
