namespace ViaCheck.Models;

// Resultado de aplicar las fórmulas financieras a un escenario
public class ResultadoSimulacion
{
    public double ComisionPasarela { get; init; }     // por venta
    public double MargenUnitario { get; init; }       // ganancia por unidad antes de publicidad
    public double Clics { get; init; }
    public int VentasEstimadas { get; init; }
    public double Ingresos { get; init; }
    public double UtilidadNeta { get; init; }
    public double MargenNeto { get; init; }           // %
    public double Roi { get; init; }                  // %
    public double? CacReal { get; init; }             // null si no hay ventas
    public double CacMaximo { get; init; }
    public int? VentasMinimas { get; init; }          // punto de equilibrio
    public double? ConversionMinima { get; init; }    // %
    public double PrecioConIva { get; init; }         // precio final al consumidor
    public bool EsViable { get; init; }
}
