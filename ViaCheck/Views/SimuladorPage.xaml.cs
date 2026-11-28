using ViaCheck.ViewModels;

namespace ViaCheck.Views;

public partial class SimuladorPage : ContentPage
{
    private bool? _modoMovil;

    // MVVM: la página solo conecta la vista con su ViewModel
    public SimuladorPage(SimuladorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Diseño adaptable: en pantallas angostas (teléfono Android) se apila en una sola columna
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width <= 0) return;

        bool movil = width < 700;
        if (_modoMovil == movil) return;
        _modoMovil = movil;

        Raiz.ColumnDefinitions.Clear();
        Raiz.RowDefinitions.Clear();
        Raiz.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        Raiz.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        if (movil)
        {
            Raiz.Padding = new Thickness(14, 12);
            Raiz.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Raiz.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetColumnSpan(Encabezado, 1);
            Grid.SetRow(Formulario, 1);
            Grid.SetRow(Resultados, 2);
            Grid.SetColumn(Resultados, 0);
        }
        else
        {
            Raiz.Padding = new Thickness(24, 18);
            Raiz.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Raiz.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Grid.SetColumnSpan(Encabezado, 2);
            Grid.SetRow(Formulario, 1);
            Grid.SetRow(Resultados, 1);
            Grid.SetColumn(Resultados, 1);
        }

        // Indicadores: 2 columnas en teléfono, 3 en escritorio
        int columnas = movil ? 2 : 3;
        Kpis.ColumnDefinitions.Clear();
        Kpis.RowDefinitions.Clear();
        for (int c = 0; c < columnas; c++)
            Kpis.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        int filas = (Kpis.Children.Count + columnas - 1) / columnas;
        for (int f = 0; f < filas; f++)
            Kpis.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        for (int i = 0; i < Kpis.Children.Count; i++)
        {
            var hijo = (BindableObject)Kpis.Children[i];
            Grid.SetRow(hijo, i / columnas);
            Grid.SetColumn(hijo, i % columnas);
        }
    }
}
