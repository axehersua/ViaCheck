using ViaCheck.Models;

namespace ViaCheck.Services;

// CONTRATO: cualquier calculadora debe saber evaluar un escenario
public interface ICalculadoraFinanciera
{
    ResultadoSimulacion Calcular(Escenario e);
}

// Implementación con las fórmulas definidas en el Progreso 1
public class CalculadoraFinanciera : ICalculadoraFinanciera
{
    // IVA vigente en Ecuador (el precio de venta se ingresa sin IVA)
    public const double TasaIva = 0.15;

    public ResultadoSimulacion Calcular(Escenario e)
    {
        // 1. Comisión de la pasarela por cada venta
        double comision = Math.Round(e.PrecioVenta * e.ComisionPorcentaje / 100 + e.ComisionFija, 2, MidpointRounding.AwayFromZero);

        // 2. Margen por unidad (antes de publicidad)
        double margenUnitario = e.PrecioVenta - e.CostoProducto - comision - e.CostoEnvio - e.CostoEmpaque;

        // 3. Proyección de ventas
        double clics = e.CostoPorClic > 0 ? e.Presupuesto / e.CostoPorClic : 0;
        int ventas = (int)Math.Floor(clics * e.TasaConversion / 100 + 1e-9);

        // 4. Indicadores
        double ingresos = ventas * e.PrecioVenta;
        double utilidad = ventas * margenUnitario - e.Presupuesto;
        double margenNeto = ingresos > 0 ? utilidad / ingresos * 100 : 0;
        double roi = e.Presupuesto > 0 ? utilidad / e.Presupuesto * 100 : 0;
        double? cacReal = ventas > 0 ? e.Presupuesto / ventas : null;
        double cacMaximo = Math.Max(margenUnitario, 0);

        // 5. Punto de equilibrio
        int? ventasMinimas = margenUnitario > 0 ? (int)Math.Ceiling(e.Presupuesto / margenUnitario) : null;
        double? conversionMinima = ventasMinimas.HasValue && clics > 0 ? ventasMinimas.Value / clics * 100 : null;

        // 6. Diagnóstico: viable si el CAC real no supera al CAC máximo
        bool viable = ventas > 0 && margenUnitario > 0 && cacReal <= cacMaximo;

        return new ResultadoSimulacion
        {
            ComisionPasarela = comision,
            MargenUnitario = margenUnitario,
            Clics = clics,
            VentasEstimadas = ventas,
            Ingresos = ingresos,
            UtilidadNeta = utilidad,
            MargenNeto = margenNeto,
            Roi = roi,
            CacReal = cacReal,
            CacMaximo = cacMaximo,
            VentasMinimas = ventasMinimas,
            ConversionMinima = conversionMinima,
            PrecioConIva = Math.Round(e.PrecioVenta * (1 + TasaIva), 2, MidpointRounding.AwayFromZero),
            EsViable = viable
        };
    }
}
