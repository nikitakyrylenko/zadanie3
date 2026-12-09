namespace MiniHelpDesk.Models;

/*
klasa: Ticket

opis:
Przechowuje dane pojedynczego zgłoszenia technicznego i powiadamia widok o zmianach właściwości.

pola / właściwości:
Id, Guid, unikalny identyfikator zgłoszenia
Name, string, nazwa zgłoszenia
Description, string, opis problemu
Priority, string, priorytet zgłoszenia (Niski / Średni / Wysoki)
Status, string, aktualny status zgłoszenia (Nowe / W trakcie / Zamknięte)
*/
public class Ticket : ObservableObject
{
    private string _name = "";
    private string _description = "";
    private string _priority = "Średni";
    private string _status = "Nowe";

    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public string Description { get => _description; set => SetProperty(ref _description, value); }
    public string Priority { get => _priority; set => SetProperty(ref _priority, value); }
    public string Status { get => _status; set => SetProperty(ref _status, value); }

    /*
    funkcja: Clone

    opis:
    Tworzy kopię zgłoszenia, zachowując jego identyfikator.

    parametry:
    brak

    zwraca:
    Ticket, kopia bieżącego zgłoszenia
    */
    public Ticket Clone() => new()
    {
        Id = Id,
        Name = Name,
        Description = Description,
        Priority = Priority,
        Status = Status
    };
}
