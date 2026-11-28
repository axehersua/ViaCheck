# ViaCheck – Simulador Financiero de Viabilidad para E-Commerce

**NexoFin Solutions** · Desarrollo Multiplataforma · UDLA (Quito, Ecuador)

> «Antes de invertir en publicidad, comprueba si vas a ganar.»

ViaCheck es una aplicación **.NET MAUI (.NET 10)** que calcula si un producto vendido en línea deja ganancia real
después de restar la comisión de la pasarela de pago, el envío, el empaque y la publicidad en Meta Ads o Google Ads.

## Funcionalidades

- Cálculo instantáneo del **margen neto**, **ROI de la campaña**, **utilidad neta**, **CAC real** y **CAC máximo permitido**.
- Alerta visual: **PROYECTO VIABLE** (verde) o **RIESGO DE PÉRDIDA** (rojo).
- Punto de equilibrio (ventas y conversión mínimas) y precio final con IVA (15 %).
- CRUD de escenarios en una base de datos local **SQLite** (sqlite-net-pcl).
- Navegación con **Shell** (pestañas Inicio, Simulador y Escenarios) y paso de parámetros para editar.

## Arquitectura

Patrón **MVVM** con inyección de dependencias:

| Carpeta | Contenido |
|---|---|
| `Models` | `Escenario` (tabla SQLite) y `ResultadoSimulacion` |
| `Services` | `ICalculadoraFinanciera` / `CalculadoraFinanciera` y `IDatabaseService` / `DatabaseService` |
| `ViewModels` | `BaseViewModel` (`INotifyPropertyChanged`), `SimuladorViewModel`, `EscenariosViewModel` |
| `Views` | `InicioPage`, `SimuladorPage`, `EscenariosPage` (XAML) |
| `Resources/Styles` | `NexoFinTema.xaml` con colores y estilos reutilizables |

## Cómo ejecutar

1. Abrir `ViaCheck.slnx` en Visual Studio 2026 con la carga de trabajo de .NET MAUI.
2. Seleccionar **Windows Machine** como destino.
3. Presionar **F5**.

## Integrantes

Axel Hernandez · Solange Villacis · Juan Pablo Toapanta · Manuel Aizaga
