using MiniHelpDesk.ViewModels;

namespace MiniHelpDesk;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = new MainViewModel();
    }
}
