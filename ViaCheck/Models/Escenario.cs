using SQLite;

namespace ViaCheck.Models;

// MODELO: un escenario de simulación que se guarda en la base de datos SQLite
[Table("Escenarios")]
public class Escenario
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [MaxLength(80)]
    public string Nombre { get; set; } = "";

    [MaxLength(40)]
    public string Pasarela { get; set; } = "";

    // Datos que ingresa el usuario
    public double PrecioVenta { get; set; }
    public double CostoProducto { get; set; }
    public double ComisionPorcentaje { get; set; }
    public double ComisionFija { get; set; }
    public double CostoEnvio { get; set; }
    public double CostoEmpaque { get; set; }
    public double Presupuesto { get; set; }
    public double CostoPorClic { get; set; }
    public double TasaConversion { get; set; }

    // Resultados guardados al momento de registrar el escenario
    public double UtilidadNeta { get; set; }
    public double Roi { get; set; }
    public bool EsViable { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    // Propiedades calculadas solo para la interfaz (no se guardan en SQLite)
    [Ignore]
    public string Estado => EsViable ? "PROYECTO VIABLE" : "RIESGO DE PÉRDIDA";

    [Ignore]
    public Color ColorEstado => EsViable ? Color.FromArgb("#16A34A") : Color.FromArgb("#DC2626");

    [Ignore]
    public string Resumen =>
        $"Precio USD {PrecioVenta:N2}  ·  Publicidad USD {Presupuesto:N2}  ·  Conversión {TasaConversion:N1} %";

    [Ignore]
    public string Indicadores =>
        $"Utilidad neta USD {UtilidadNeta:N2}  ·  ROI {Roi:N1} %";

    [Ignore]
    public string FechaTexto => FechaCreacion.ToString("dd/MM/yyyy HH:mm");
}
