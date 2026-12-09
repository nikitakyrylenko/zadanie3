using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHelpDesk.CQRS;
using MiniHelpDesk.Data;
using MiniHelpDesk.Models;
using MiniHelpDesk.Validation;
using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk.Tests;

/*
klasa: TicketTests

opis:
Testy jednostkowe MSTest: walidacja, handlery komend, CommandBus, powiadomienia Observable i ViewModel.

pola / właściwości:
brak
*/
[TestClass]
public class TicketTests
{
    [TestMethod]
    public void ValidTicket_HasNoErrors()
    {
        var errors = new TicketValidator().Validate(new Ticket { Name = "Komputer", Description = "Nie działa ekran", Priority = "Wysoki" });
        Assert.AreEqual(0, errors.Count);
    }

    [TestMethod]
    public void ShortName_IsRejected()
    {
        var errors = new TicketValidator().Validate(new Ticket { Name = "ab", Description = "Nie działa ekran", Priority = "Średni" });
        Assert.IsTrue(errors.ContainsKey("Name"));
    }

    [TestMethod]
    public void Name_IsTrimmedBeforeValidation()
    {
        var validator = new TicketValidator();
        var tooShort = validator.Validate(new Ticket { Name = "  ab  ", Description = "Nie działa ekran", Priority = "Niski" });
        var ok = validator.Validate(new Ticket { Name = "  abc  ", Description = "Nie działa ekran", Priority = "Niski" });
        Assert.IsTrue(tooShort.ContainsKey("Name"));
        Assert.IsFalse(ok.ContainsKey("Name"));
    }

    [TestMethod]
    public void ShortDescription_IsRejected()
    {
        var errors = new TicketValidator().Validate(new Ticket { Name = "Drukarka", Description = "         x ", Priority = "Niski" });
        Assert.IsTrue(errors.ContainsKey("Description"));
    }

    [TestMethod]
    public void MissingPriority_IsRejected()
    {
        var errors = new TicketValidator().Validate(new Ticket { Name = "Drukarka", Description = "Nie drukuje dokumentów", Priority = "" });
        Assert.IsTrue(errors.ContainsKey("Priority"));
    }

    [TestMethod]
    public void AddHandler_CreatesTicketWithNewStatus()
    {
        var repo = new InMemoryTicketRepository();
        var handler = new AddTicketHandler(repo, new TicketValidator());
        var ticket = handler.Handle(new("Awaria sieci", "Brak połączenia z internetem", "Wysoki"));
        Assert.AreEqual("Nowe", ticket.Status);
        Assert.AreEqual(1, repo.GetAll().Count);
    }

    [TestMethod]
    public void AddHandler_InvalidData_IsNotSaved()
    {
        var repo = new InMemoryTicketRepository();
        var handler = new AddTicketHandler(repo, new TicketValidator());
        Assert.ThrowsException<TicketValidationException>(() => handler.Handle(new("ab", "krótki", "")));
        Assert.AreEqual(0, repo.GetAll().Count);
    }

    [TestMethod]
    public void DeleteHandler_RemovesTicket()
    {
        var repo = new InMemoryTicketRepository();
        var ticket = new Ticket { Name = "Komputer", Description = "Nie uruchamia się system", Priority = "Średni" };
        repo.Add(ticket);
        Assert.IsTrue(new DeleteTicketHandler(repo).Handle(new(ticket.Id)));
        Assert.AreEqual(0, repo.GetAll().Count);
    }

    [TestMethod]
    public void StatusChange_NotifiesPropertyChanged()
    {
        var repo = new InMemoryTicketRepository();
        var ticket = new Ticket { Name = "Monitor", Description = "Brak obrazu na monitorze", Priority = "Niski" };
        repo.Add(ticket);
        var notified = false;
        ticket.PropertyChanged += (_, e) => notified = e.PropertyName == nameof(Ticket.Status);
        Assert.IsTrue(new ChangeTicketStatusHandler(repo).Handle(new(ticket.Id, "W trakcie")));
        Assert.IsTrue(notified);
        Assert.AreEqual("W trakcie", ticket.Status);
    }

    [TestMethod]
    public void StatusChange_InvalidStatus_IsRejected()
    {
        var repo = new InMemoryTicketRepository();
        var ticket = new Ticket { Name = "Monitor", Description = "Brak obrazu na monitorze", Priority = "Niski" };
        repo.Add(ticket);
        Assert.IsFalse(new ChangeTicketStatusHandler(repo).Handle(new(ticket.Id, "Nieznany")));
        Assert.AreEqual("Nowe", ticket.Status);
    }

    [TestMethod]
    public void EditHandler_UpdatesTicket()
    {
        var repo = new InMemoryTicketRepository();
        var ticket = new Ticket { Name = "Laptop", Description = "Nie ładuje się bateria", Priority = "Średni" };
        repo.Add(ticket);
        var handler = new EditTicketHandler(repo, new TicketValidator());
        Assert.IsTrue(handler.Handle(new(ticket.Id, "Laptop służbowy", "Bateria nie ładuje się wcale", "Wysoki")));
        Assert.AreEqual("Laptop służbowy", ticket.Name);
        Assert.AreEqual("Wysoki", ticket.Priority);
    }

    [TestMethod]
    public void EditHandler_RejectsInvalidData()
    {
        var repo = new InMemoryTicketRepository();
        var ticket = new Ticket { Name = "Laptop", Description = "Nie ładuje się bateria", Priority = "Średni" };
        repo.Add(ticket);
        var handler = new EditTicketHandler(repo, new TicketValidator());
        Assert.ThrowsException<TicketValidationException>(() => handler.Handle(new(ticket.Id, "x", "Nie ładuje się bateria", "Średni")));
        Assert.AreEqual("Laptop", ticket.Name);
    }

    [TestMethod]
    public void CommandBus_WithoutHandler_Throws()
    {
        var bus = new CommandBus();
        Assert.ThrowsException<InvalidOperationException>(() => bus.Send<DeleteTicketCommand, bool>(new(Guid.NewGuid())));
    }

    [TestMethod]
    public void ViewModel_InvalidForm_DoesNotAddTicket()
    {
        var vm = new MainViewModel();
        vm.Name = "ab";
        vm.Description = "krótki";
        vm.SaveCommand.Execute(null);
        Assert.AreEqual(0, vm.Tickets.Count);
        Assert.IsTrue(vm.NameError.Length > 0);
    }

    [TestMethod]
    public void ViewModel_StatusChange_KeepsListAndUpdatesCounters()
    {
        var vm = new MainViewModel();
        vm.Name = "Drukarka";
        vm.Description = "Nie drukuje dokumentów";
        vm.Priority = "Wysoki";
        vm.SaveCommand.Execute(null);
        Assert.AreEqual(1, vm.Tickets.Count);
        Assert.AreEqual(1, vm.OpenCount);

        var collectionChanges = 0;
        vm.Tickets.CollectionChanged += (_, _) => collectionChanges++;
        vm.SetClosedCommand.Execute(vm.Tickets[0]);

        Assert.AreEqual(0, collectionChanges);
        Assert.AreEqual(1, vm.TotalCount);
        Assert.AreEqual(0, vm.OpenCount);
    }
}

/*
klasa: TestRunner

opis:
Uruchamia metody testowe MSTest bez tworzenia osobnego projektu testowego (przycisk "Uruchom testy").

pola / właściwości:
brak
*/
public static class TestRunner
{
    /*
    funkcja: RunAllAsync

    opis:
    Odszukuje metody oznaczone atrybutem [TestMethod], uruchamia je i przygotowuje podsumowanie.

    parametry:
    brak

    zwraca:
    Task<string>, raport z liczby zaliczonych i niezaliczonych testów
    */
    public static Task<string> RunAllAsync()
    {
        return Task.Run(() =>
        {
            var methods = typeof(TicketTests).GetMethods()
                .Where(m => m.GetCustomAttributes(typeof(TestMethodAttribute), false).Length > 0);
            var passed = 0;
            var failed = new List<string>();
            foreach (var method in methods)
            {
                try
                {
                    method.Invoke(Activator.CreateInstance(typeof(TicketTests)), null);
                    passed++;
                }
                catch (Exception ex)
                {
                    failed.Add($"{method.Name}: {(ex.InnerException ?? ex).Message}");
                }
            }
            return $"Testy MSTest: {passed}/{passed + failed.Count} zaliczonych." +
                   (failed.Count == 0 ? " Wszystkie testy zakończone powodzeniem." : "\n" + string.Join("\n", failed));
        });
    }
}
