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

    private bool? _modoMovil;

    // Diseño adaptable: en teléfono (Android) el logo va arriba y las tarjetas se apilan
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width <= 0) return;

        bool movil = width < 700;
        if (_modoMovil == movil) return;
        _modoMovil = movil;

        Contenido.Padding = movil ? new Thickness(14, 12) : new Thickness(32, 24);

        Cabecera.ColumnDefinitions.Clear();
        Cabecera.RowDefinitions.Clear();
        if (movil)
        {
            Cabecera.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Cabecera.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Cabecera.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            LogoMarca.HorizontalOptions = LayoutOptions.Start;
            Grid.SetRow(TextoMarca, 1);
            Grid.SetColumn(TextoMarca, 0);
        }
        else
        {
            Cabecera.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            Cabecera.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            LogoMarca.HorizontalOptions = LayoutOptions.Fill;
            Grid.SetRow(TextoMarca, 0);
            Grid.SetColumn(TextoMarca, 1);
        }

        Tarjetas.ColumnDefinitions.Clear();
        Tarjetas.RowDefinitions.Clear();
        int columnas = movil ? 1 : 3;
        for (int c = 0; c < columnas; c++)
            Tarjetas.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        for (int i = 0; i < Tarjetas.Children.Count; i++)
        {
            if (i % columnas == 0)
                Tarjetas.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            var hijo = (BindableObject)Tarjetas.Children[i];
            Grid.SetRow(hijo, i / columnas);
            Grid.SetColumn(hijo, i % columnas);
        }
    }

    private async void Comenzar_Clicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//simulador");

    private async void VerEscenarios_Clicked(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("//escenarios");
}
