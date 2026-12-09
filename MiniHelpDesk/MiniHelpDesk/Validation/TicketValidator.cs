using MiniHelpDesk.Models;

namespace MiniHelpDesk.Validation;

/*
klasa: TicketValidator

opis:
Sprawdza poprawność danych zgłoszenia przed zapisem. Ta sama logika jest używana przez formularz i handlery komend.

pola / właściwości:
ValidPriorities, IReadOnlyList<string>, dozwolone wartości priorytetu
*/
public class TicketValidator
{
    public static IReadOnlyList<string> ValidPriorities { get; } = new[] { "Niski", "Średni", "Wysoki" };

    /*
    funkcja: Validate

    opis:
    Sprawdza nazwę (min. 3 znaki), opis (min. 10 znaków, po obcięciu spacji na brzegach) i priorytet.
    Zwraca błędy przypisane do nazw pól.

    parametry:
    ticket, Ticket, zgłoszenie przeznaczone do walidacji

    zwraca:
    Dictionary<string, string>, słownik błędów (klucze: Name, Description, Priority); pusty oznacza poprawne dane
    */
    public Dictionary<string, string> Validate(Ticket ticket)
    {
        var errors = new Dictionary<string, string>();
        var name = (ticket.Name ?? "").Trim();
        var description = (ticket.Description ?? "").Trim();

        if (name.Length < 3)
            errors["Name"] = "Nazwa musi mieć co najmniej 3 znaki.";
        if (description.Length < 10)
            errors["Description"] = "Opis musi mieć co najmniej 10 znaków.";
        if (string.IsNullOrEmpty(ticket.Priority) || !ValidPriorities.Contains(ticket.Priority))
            errors["Priority"] = "Wybierz priorytet: Niski, Średni lub Wysoki.";

        return errors;
    }
}
