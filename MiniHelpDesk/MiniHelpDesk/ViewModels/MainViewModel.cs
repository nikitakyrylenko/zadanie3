using System.Collections.ObjectModel;
using System.Windows.Input;
using MiniHelpDesk.CQRS;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Tests;
using MiniHelpDesk.Validation;

namespace MiniHelpDesk.ViewModels;

/*
klasa: MainViewModel

opis:
Łączy widok z logiką aplikacji. Obsługuje formularz, walidację w trakcie wpisywania, listę zgłoszeń,
liczniki oraz komendy dodawania, edycji, usuwania i zmiany statusu (przez CommandBus).

pola / właściwości:
Tickets, ObservableCollection<Ticket>, obserwowalna lista zgłoszeń
Priorities, IReadOnlyList<string>, lista priorytetów do wyboru
Name, string, nazwa wpisywana w formularzu
Description, string, opis wpisywany w formularzu
Priority, string, wybrany priorytet
SelectedTicket, Ticket?, aktualnie wybrane zgłoszenie na liście
NameError, string, komunikat błędu pola Nazwa
DescriptionError, string, komunikat błędu pola Opis
PriorityError, string, komunikat błędu pola Priorytet
Message, string, komunikat dla użytkownika
IsEditing, bool, informacja czy formularz edytuje istniejące zgłoszenie
SaveButtonText, string, tekst przycisku zapisu zależny od trybu
TotalCount, int, liczba wszystkich zgłoszeń
OpenCount, int, liczba zgłoszeń niezakończonych (status inny niż Zamknięte)
SaveCommand, ICommand, zapisuje nowe zgłoszenie lub zmiany edytowanego
ClearCommand, ICommand, czyści formularz i kończy edycję
DeleteCommand, ICommand, usuwa zgłoszenie
EditCommand, ICommand, wczytuje zgłoszenie do formularza
SetNewCommand, ICommand, ustawia status Nowe
SetInProgressCommand, ICommand, ustawia status W trakcie
SetClosedCommand, ICommand, ustawia status Zamknięte
RunTestsCommand, ICommand, uruchamia testy MSTest z poziomu aplikacji
*/
public class MainViewModel : ObservableObject
{
    private readonly ITicketRepository _repository = new InMemoryTicketRepository();
    private readonly TicketValidator _validator = new();
    private readonly CommandBus _bus = new();
    private readonly TicketQueryHandler _queryHandler;

    private string _name = "";
    private string _description = "";
    private string _priority = "";
    private Ticket? _selectedTicket;
    private string _nameError = "";
    private string _descriptionError = "";
    private string _priorityError = "";
    private string _message = "";
    private Guid? _editingId;
    private bool _isResetting;
    private int _totalCount;
    private int _openCount;

    public ObservableCollection<Ticket> Tickets { get; } = new();
    public IReadOnlyList<string> Priorities { get; } = TicketValidator.ValidPriorities;

    public string Name
    {
        get => _name;
        set { if (SetProperty(ref _name, value ?? "")) ValidateForm(); }
    }

    public string Description
    {
        get => _description;
        set { if (SetProperty(ref _description, value ?? "")) ValidateForm(); }
    }

    public string Priority
    {
        get => _priority;
        set { if (SetProperty(ref _priority, value ?? "")) ValidateForm(); }
    }

    public Ticket? SelectedTicket { get => _selectedTicket; set => SetProperty(ref _selectedTicket, value); }
    public string NameError { get => _nameError; private set => SetProperty(ref _nameError, value); }
    public string DescriptionError { get => _descriptionError; private set => SetProperty(ref _descriptionError, value); }
    public string PriorityError { get => _priorityError; private set => SetProperty(ref _priorityError, value); }
    public string Message { get => _message; private set => SetProperty(ref _message, value); }
    public bool IsEditing => _editingId.HasValue;
    public string SaveButtonText => IsEditing ? "Zapisz zmiany" : "Dodaj zgłoszenie";
    public int TotalCount { get => _totalCount; private set => SetProperty(ref _totalCount, value); }
    public int OpenCount { get => _openCount; private set => SetProperty(ref _openCount, value); }

    public ICommand SaveCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand SetNewCommand { get; }
    public ICommand SetInProgressCommand { get; }
    public ICommand SetClosedCommand { get; }
    public ICommand RunTestsCommand { get; }

    public MainViewModel()
    {
        _queryHandler = new TicketQueryHandler(_repository);
        _bus.Register(new AddTicketHandler(_repository, _validator));
        _bus.Register(new DeleteTicketHandler(_repository));
        _bus.Register(new ChangeTicketStatusHandler(_repository));
        _bus.Register(new EditTicketHandler(_repository, _validator));

        SaveCommand = new RelayCommand(Save);
        ClearCommand = new RelayCommand(() => { ResetForm(); Message = ""; });
        DeleteCommand = new RelayCommand(p => DeleteTicket(p as Ticket ?? SelectedTicket));
        EditCommand = new RelayCommand(p => BeginEdit(p as Ticket ?? SelectedTicket));
        SetNewCommand = new RelayCommand(p => ChangeStatus(p as Ticket ?? SelectedTicket, "Nowe"));
        SetInProgressCommand = new RelayCommand(p => ChangeStatus(p as Ticket ?? SelectedTicket, "W trakcie"));
        SetClosedCommand = new RelayCommand(p => ChangeStatus(p as Ticket ?? SelectedTicket, "Zamknięte"));
        RunTestsCommand = new RelayCommand(RunTests);

        LoadTickets();
    }

    // Walidacja w trakcie wpisywania - działa na polach formularza.
    private void ValidateForm()
    {
        if (_isResetting) return;
        var errors = _validator.Validate(new Ticket { Name = Name, Description = Description, Priority = Priority });
        NameError = errors.GetValueOrDefault("Name", "");
        DescriptionError = errors.GetValueOrDefault("Description", "");
        PriorityError = errors.GetValueOrDefault("Priority", "");
    }

    private bool HasErrors =>
        !string.IsNullOrEmpty(NameError) || !string.IsNullOrEmpty(DescriptionError) || !string.IsNullOrEmpty(PriorityError);

    private void SetEditingId(Guid? id)
    {
        _editingId = id;
        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    // Czyści formularz bez pokazywania błędów walidacji pustych pól.
    private void ResetForm()
    {
        _isResetting = true;
        try
        {
            Name = "";
            Description = "";
            Priority = "";
        }
        finally
        {
            _isResetting = false;
        }
        NameError = "";
        DescriptionError = "";
        PriorityError = "";
        SelectedTicket = null;
        SetEditingId(null);
    }

    private void Save()
    {
        ValidateForm();
        if (HasErrors)
        {
            Message = "Popraw błędy formularza przed zapisem.";
            return;
        }

        try
        {
            if (_editingId is Guid id)
            {
                var edited = _bus.Send<EditTicketCommand, bool>(new(id, Name, Description, Priority));
                ResetForm();
                Message = edited ? "Zapisano zmiany zgłoszenia." : "Nie znaleziono edytowanego zgłoszenia.";
            }
            else
            {
                var ticket = _bus.Send<AddTicketCommand, Ticket>(new(Name, Description, Priority));
                Tickets.Add(ticket); // ObservableCollection powiadamia listę - bez przeładowania
                ResetForm();
                Message = "Dodano nowe zgłoszenie.";
            }
            RefreshCounters();
        }
        catch (TicketValidationException ex)
        {
            NameError = ex.Errors.GetValueOrDefault("Name", "");
            DescriptionError = ex.Errors.GetValueOrDefault("Description", "");
            PriorityError = ex.Errors.GetValueOrDefault("Priority", "");
            Message = "Nie zapisano zgłoszenia — sprawdź pola.";
        }
    }

    private void BeginEdit(Ticket? ticket)
    {
        if (ticket is null)
        {
            Message = "Najpierw wybierz zgłoszenie z listy.";
            return;
        }

        SelectedTicket = ticket;
        SetEditingId(ticket.Id);
        Name = ticket.Name;
        Description = ticket.Description;
        Priority = ticket.Priority;
        ValidateForm();
        Message = "Edycja zgłoszenia — zmień dane i zapisz.";
    }

    private void DeleteTicket(Ticket? ticket)
    {
        if (ticket is null)
        {
            Message = "Najpierw wybierz zgłoszenie.";
            return;
        }

        if (!_bus.Send<DeleteTicketCommand, bool>(new(ticket.Id)))
        {
            Message = "Nie udało się usunąć zgłoszenia.";
            return;
        }

        Tickets.Remove(ticket);
        if (_editingId == ticket.Id)
            ResetForm();
        else if (SelectedTicket == ticket)
            SelectedTicket = null;

        RefreshCounters();
        Message = "Usunięto zgłoszenie.";
    }

    private void ChangeStatus(Ticket? ticket, string status)
    {
        if (ticket is null)
        {
            Message = "Najpierw wybierz zgłoszenie.";
            return;
        }

        if (_bus.Send<ChangeTicketStatusCommand, bool>(new(ticket.Id, status)))
        {
            RefreshCounters(); // lista nie jest czyszczona - karta odświeża się przez PropertyChanged
            Message = $"Zmieniono status na: {status}.";
        }
        else
        {
            Message = "Nie udało się zmienić statusu.";
        }
    }

    private void LoadTickets()
    {
        Tickets.Clear();
        foreach (var ticket in _queryHandler.Handle(new GetTicketsQuery()))
            Tickets.Add(ticket);
        RefreshCounters();
    }

    private void RefreshCounters()
    {
        TotalCount = Tickets.Count;
        OpenCount = Tickets.Count(t => t.Status != "Zamknięte");
    }

    private async void RunTests()
    {
        Message = "Uruchamianie testów...";
        Message = await TestRunner.RunAllAsync();
    }
}
