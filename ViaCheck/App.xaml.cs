namespace ViaCheck;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = "ViaCheck · NexoFin Solutions",
            Width = 1280,
            Height = 860
        };
    }
}
