using System.Globalization;
using System.Windows.Input;
using ViaCheck.Models;
using ViaCheck.Services;

namespace ViaCheck.ViewModels;

// VIEWMODEL del simulador: recibe los datos del formulario, calcula y guarda
public class SimuladorViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ICalculadoraFinanciera _calculadora;
    private readonly IDatabaseService _db;

    private int _idEnEdicion;   // 0 = escenario nuevo

    public SimuladorViewModel(ICalculadoraFinanciera calculadora, IDatabaseService db)
    {
        _calculadora = calculadora;
        _db = db;

        GuardarCommand = new Command(async () => await GuardarAsync());
        NuevoCommand = new Command(Limpiar);

        Limpiar();
    }

    public ICommand GuardarCommand { get; }
    public ICommand NuevoCommand { get; }

    public List<string> Pasarelas { get; } =
        ["Payphone", "Kushki", "Datafast", "PayPal", "Otra"];

    // ===== Datos del formulario (texto, para aceptar coma o punto decimal) =====
    private string _nombre = "";
    public string Nombre { get => _nombre; set => SetProperty(ref _nombre, value); }

    private string? _pasarela;
    public string? Pasarela { get => _pasarela; set => SetProperty(ref _pasarela, value); }

    private string _precioVenta = "";
    public string PrecioVenta { get => _precioVenta; set { if (SetProperty(ref _precioVenta, value)) Recalcular(); } }

    private string _costoProducto = "";
    public string CostoProducto { get => _costoProducto; set { if (SetProperty(ref _costoProducto, value)) Recalcular(); } }

    private string _comisionPorcentaje = "";
    public string ComisionPorcentaje { get => _comisionPorcentaje; set { if (SetProperty(ref _comisionPorcentaje, value)) Recalcular(); } }

    private string _comisionFija = "";
    public string ComisionFija { get => _comisionFija; set { if (SetProperty(ref _comisionFija, value)) Recalcular(); } }

    private string _costoEnvio = "";
    public string CostoEnvio { get => _costoEnvio; set { if (SetProperty(ref _costoEnvio, value)) Recalcular(); } }

    private string _costoEmpaque = "";
    public string CostoEmpaque { get => _costoEmpaque; set { if (SetProperty(ref _costoEmpaque, value)) Recalcular(); } }

    private string _presupuesto = "";
    public string Presupuesto { get => _presupuesto; set { if (SetProperty(ref _presupuesto, value)) Recalcular(); } }

    private string _costoPorClic = "";
    public string CostoPorClic { get => _costoPorClic; set { if (SetProperty(ref _costoPorClic, value)) Recalcular(); } }

    private string _tasaConversion = "";
    public string TasaConversion { get => _tasaConversion; set { if (SetProperty(ref _tasaConversion, value)) Recalcular(); } }

    // ===== Resultados que se muestran en la vista =====
    private string _titulo = "Nuevo escenario";
    public string Titulo { get => _titulo; set => SetProperty(ref _titulo, value); }

    private string _margenNetoTexto = "—";
    public string MargenNetoTexto { get => _margenNetoTexto; set => SetProperty(ref _margenNetoTexto, value); }

    private string _roiTexto = "—";
    public string RoiTexto { get => _roiTexto; set => SetProperty(ref _roiTexto, value); }

    private string _utilidadTexto = "—";
    public string UtilidadTexto { get => _utilidadTexto; set => SetProperty(ref _utilidadTexto, value); }

    private string _ventasTexto = "—";
    public string VentasTexto { get => _ventasTexto; set => SetProperty(ref _ventasTexto, value); }

    private string _cacRealTexto = "—";
    public string CacRealTexto { get => _cacRealTexto; set => SetProperty(ref _cacRealTexto, value); }

    private string _cacMaximoTexto = "—";
    public string CacMaximoTexto { get => _cacMaximoTexto; set => SetProperty(ref _cacMaximoTexto, value); }

    private string _detalleTexto = "";
    public string DetalleTexto { get => _detalleTexto; set => SetProperty(ref _detalleTexto, value); }

    private string _ivaTexto = "";
    public string IvaTexto { get => _ivaTexto; set => SetProperty(ref _ivaTexto, value); }

    private string _equilibrioTexto = "";
    public string EquilibrioTexto { get => _equilibrioTexto; set => SetProperty(ref _equilibrioTexto, value); }

    private string _estadoTexto = "COMPLETA LOS DATOS";
    public string EstadoTexto { get => _estadoTexto; set => SetProperty(ref _estadoTexto, value); }

    private string _estadoDetalle = "Ingresa el precio, los costos y la campaña para evaluar el proyecto.";
    public string EstadoDetalle { get => _estadoDetalle; set => SetProperty(ref _estadoDetalle, value); }

    private Color _estadoColor = Color.FromArgb("#64748B");
    public Color EstadoColor { get => _estadoColor; set => SetProperty(ref _estadoColor, value); }

    private Color _estadoFondo = Color.FromArgb("#F1F5F9");
    public Color EstadoFondo { get => _estadoFondo; set => SetProperty(ref _estadoFondo, value); }

    // ===== Navegación con parámetros: Shell entrega ?id=N para editar =====
    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var valor) && int.TryParse(valor?.ToString(), out int id) && id > 0)
        {
            var escenario = await _db.ObtenerPorIdAsync(id);
            if (escenario is not null)
                Cargar(escenario);
        }
        query.Clear();
    }

    private void Cargar(Escenario e)
    {
        _idEnEdicion = e.Id;
        Titulo = $"Editando: {e.Nombre}";
        Nombre = e.Nombre;
        Pasarela = string.IsNullOrEmpty(e.Pasarela) ? null : e.Pasarela;
        PrecioVenta = Texto(e.PrecioVenta);
        CostoProducto = Texto(e.CostoProducto);
        ComisionPorcentaje = Texto(e.ComisionPorcentaje);
        ComisionFija = Texto(e.ComisionFija);
        CostoEnvio = Texto(e.CostoEnvio);
        CostoEmpaque = Texto(e.CostoEmpaque);
        Presupuesto = Texto(e.Presupuesto);
        CostoPorClic = Texto(e.CostoPorClic);
        TasaConversion = Texto(e.TasaConversion);
        Recalcular();
    }

    private void Limpiar()
    {
        _idEnEdicion = 0;
        Titulo = "Nuevo escenario";
        Nombre = "";
        Pasarela = null;
        PrecioVenta = CostoProducto = ComisionPorcentaje = ComisionFija = "";
        CostoEnvio = CostoEmpaque = Presupuesto = CostoPorClic = TasaConversion = "";
        Recalcular();
    }

    // Lee el formulario y arma el objeto Escenario
    private Escenario LeerEscenario() => new()
    {
        Id = _idEnEdicion,
        Nombre = Nombre.Trim(),
        Pasarela = Pasarela ?? "",
        PrecioVenta = Numero(PrecioVenta),
        CostoProducto = Numero(CostoProducto),
        ComisionPorcentaje = Numero(ComisionPorcentaje),
        ComisionFija = Numero(ComisionFija),
        CostoEnvio = Numero(CostoEnvio),
        CostoEmpaque = Numero(CostoEmpaque),
        Presupuesto = Numero(Presupuesto),
        CostoPorClic = Numero(CostoPorClic),
        TasaConversion = Numero(TasaConversion)
    };

    // Se ejecuta cada vez que cambia un campo: cálculo instantáneo
    private void Recalcular()
    {
        var e = LeerEscenario();

        if (e.PrecioVenta <= 0 || e.Presupuesto <= 0 || e.CostoPorClic <= 0 || e.TasaConversion <= 0)
        {
            MargenNetoTexto = RoiTexto = UtilidadTexto = VentasTexto = CacRealTexto = CacMaximoTexto = "—";
            DetalleTexto = EquilibrioTexto = IvaTexto = "";
            EstadoTexto = "COMPLETA LOS DATOS";
            EstadoDetalle = "Ingresa el precio, los costos y la campaña para evaluar el proyecto.";
            EstadoColor = Color.FromArgb("#64748B");
            EstadoFondo = Color.FromArgb("#F1F5F9");
            return;
        }

        var r = _calculadora.Calcular(e);

        MargenNetoTexto = $"{r.MargenNeto:N1} %";
        RoiTexto = $"{r.Roi:N1} %";
        UtilidadTexto = $"USD {r.UtilidadNeta:N2}";
        VentasTexto = $"{r.VentasEstimadas} uds.";
        CacRealTexto = r.CacReal is double cac ? $"USD {cac:N2}" : "Sin ventas";
        CacMaximoTexto = $"USD {r.CacMaximo:N2}";
        IvaTexto = $"Precio final al consumidor con IVA ({CalculadoraFinanciera.TasaIva:P0}): USD {r.PrecioConIva:N2}  (el precio de venta se ingresa sin IVA)";
        DetalleTexto = $"Comisión por venta: USD {r.ComisionPasarela:N2}   ·   Margen por unidad: USD {r.MargenUnitario:N2}   ·   Clics: {r.Clics:N0}";
        EquilibrioTexto = r.VentasMinimas is int vm && r.ConversionMinima is double cm
            ? $"Para no perder necesitas al menos {vm} ventas (conversión mínima de {cm:N2} %)."
            : "El margen por unidad es negativo: revisa el precio o los costos.";

        if (r.EsViable)
        {
            EstadoTexto = "PROYECTO VIABLE";
            EstadoDetalle = $"El CAC real ({CacRealTexto}) no supera el CAC máximo ({CacMaximoTexto}).";
            EstadoColor = Color.FromArgb("#16A34A");
            EstadoFondo = Color.FromArgb("#DCFCE7");
        }
        else
        {
            EstadoTexto = "RIESGO DE PÉRDIDA";
            EstadoDetalle = r.CacReal is null
                ? "Con estos datos la campaña no genera ventas."
                : $"El CAC real ({CacRealTexto}) supera el CAC máximo ({CacMaximoTexto}).";
            EstadoColor = Color.FromArgb("#DC2626");
            EstadoFondo = Color.FromArgb("#FEE2E2");
        }
    }

    // Validación y guardado en SQLite (CREATE o UPDATE)
    private async Task GuardarAsync()
    {
        var e = LeerEscenario();
        string? error = null;

        if (e.Nombre.Length < 3) error = "Escribe un nombre de al menos 3 letras para el escenario.";
        else if (e.PrecioVenta <= 0) error = "El precio de venta debe ser mayor a 0.";
        else if (e.Presupuesto <= 0 || e.CostoPorClic <= 0) error = "Ingresa el presupuesto de publicidad y el costo por clic.";
        else if (e.TasaConversion <= 0 || e.TasaConversion > 100) error = "La tasa de conversión debe estar entre 0 y 100 %.";

        if (error is not null)
        {
            await Shell.Current.DisplayAlertAsync("Validación", error, "OK");
            return;
        }

        var r = _calculadora.Calcular(e);
        e.UtilidadNeta = Math.Round(r.UtilidadNeta, 2);
        e.Roi = Math.Round(r.Roi, 1);
        e.EsViable = r.EsViable;
        if (e.Id != 0)
        {
            var original = await _db.ObtenerPorIdAsync(e.Id);
            if (original is not null) e.FechaCreacion = original.FechaCreacion;
        }

        bool esNuevo = e.Id == 0;
        await _db.GuardarAsync(e);

        await Shell.Current.DisplayAlertAsync(
            esNuevo ? "Escenario guardado" : "Escenario actualizado",
            $"«{e.Nombre}» quedó registrado como {(e.EsViable ? "PROYECTO VIABLE" : "RIESGO DE PÉRDIDA")}.",
            "OK");

        Limpiar();
        await Shell.Current.GoToAsync("//escenarios");
    }

    // ===== Utilidades de conversión =====
    private static double Numero(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return 0;
        texto = texto.Trim().Replace(",", ".");
        return double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) && v >= 0 ? v : 0;
    }

    private static string Texto(double valor) => valor.ToString("0.##", CultureInfo.InvariantCulture);
}
