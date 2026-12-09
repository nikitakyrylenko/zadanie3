namespace MiniHelpDesk;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage())
        {
            Title = "Mini HelpDesk",
            Width = 1150,
            Height = 740
        };
    }
}
