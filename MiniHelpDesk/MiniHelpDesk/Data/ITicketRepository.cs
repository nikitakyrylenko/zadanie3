using MiniHelpDesk.Models;

namespace MiniHelpDesk.Data;

/*
klasa: ITicketRepository

opis:
Interfejs repozytorium zgłoszeń. Oddziela logikę komend i zapytań od sposobu przechowywania danych.

pola / właściwości:
brak
*/
public interface ITicketRepository
{
    /*
    funkcja: GetAll

    opis:
    Zwraca kopię listy wszystkich zgłoszeń.

    parametry:
    brak

    zwraca:
    IReadOnlyList<Ticket>, lista zgłoszeń
    */
    IReadOnlyList<Ticket> GetAll();

    /*
    funkcja: GetById

    opis:
    Wyszukuje zgłoszenie na podstawie identyfikatora.

    parametry:
    id, Guid, identyfikator szukanego zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    Ticket? GetById(Guid id);

    /*
    funkcja: Add

    opis:
    Dodaje zgłoszenie do repozytorium.

    parametry:
    ticket, Ticket, zgłoszenie do dodania

    zwraca:
    void, nic nie zwraca
    */
    void Add(Ticket ticket);

    /*
    funkcja: Delete

    opis:
    Usuwa zgłoszenie o podanym identyfikatorze.

    parametry:
    id, Guid, identyfikator zgłoszenia do usunięcia

    zwraca:
    bool, true jeśli zgłoszenie zostało znalezione i usunięte
    */
    bool Delete(Guid id);

    /*
    funkcja: Update

    opis:
    Zastępuje zapisane zgłoszenie o tym samym identyfikatorze.

    parametry:
    ticket, Ticket, zgłoszenie z nowymi danymi

    zwraca:
    bool, true jeśli zgłoszenie istniało i zostało zastąpione
    */
    bool Update(Ticket ticket);
}
