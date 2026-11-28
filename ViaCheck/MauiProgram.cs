using Microsoft.Extensions.Logging;
using ViaCheck.Services;
using ViaCheck.ViewModels;
using ViaCheck.Views;

namespace ViaCheck;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // ===== Inyección de dependencias =====
        // Servicios: una sola instancia para toda la app
        builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
        builder.Services.AddSingleton<ICalculadoraFinanciera, CalculadoraFinanciera>();

        // ViewModels
        builder.Services.AddSingleton<SimuladorViewModel>();
        builder.Services.AddSingleton<EscenariosViewModel>();

        // Vistas
        builder.Services.AddTransient<InicioPage>();
        builder.Services.AddTransient<SimuladorPage>();
        builder.Services.AddTransient<EscenariosPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
