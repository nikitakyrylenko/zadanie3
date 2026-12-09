using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MiniHelpDesk.Models;

/*
klasa: ObservableObject

opis:
Klasa bazowa zapewniająca powiadamianie interfejsu o zmianie właściwości (INotifyPropertyChanged).

pola / właściwości:
PropertyChanged, PropertyChangedEventHandler?, zdarzenie informujące o zmianie właściwości
*/
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    /*
    funkcja: SetProperty

    opis:
    Ustawia nową wartość pola i zgłasza zmianę właściwości, jeśli wartość się zmieniła.

    parametry:
    field, T, pole przechowujące aktualną wartość
    value, T, nowa wartość
    propertyName, string?, nazwa właściwości wywołującej metodę

    zwraca:
    bool, true jeśli wartość została zmieniona, false jeśli była taka sama
    */
    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    /*
    funkcja: OnPropertyChanged

    opis:
    Ręcznie zgłasza zmianę wskazanej właściwości.

    parametry:
    propertyName, string?, nazwa zmienionej właściwości

    zwraca:
    void, nic nie zwraca
    */
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
