using ViaCheck.Services;

namespace ViaCheck.Views;

public partial class InicioPage : ContentPage
{
    private readonly IDatabaseService _db;

    // El servicio llega por inyección de dependencias (MauiProgram.cs)
    public InicioPage(IDatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    // Cada vez que se muestra la página, actualiza el resumen desde SQLite
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var lista = await _db.ObtenerTodosAsync();
        int viables = lista.Count(e => e.EsViable);
        lblResumen.Text = lista.Count == 0
            ? "Aún no has guardado escenarios. Empieza con tu primera simulación."
            : $"{lista.Count} escenarios guardados: {viables} viables y {lista.Count - viables} con riesgo de pérdida.";
    }

    private async void Comenzar_Clicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//simulador");

    private async void VerEscenarios_Clicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//escenarios");
}
