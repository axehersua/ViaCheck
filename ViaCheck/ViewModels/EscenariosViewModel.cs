using System.Collections.ObjectModel;
using ViaCheck.Models;
using ViaCheck.Services;

namespace ViaCheck.ViewModels;

// VIEWMODEL del listado: lee, edita y elimina escenarios guardados
public class EscenariosViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;

    public EscenariosViewModel(IDatabaseService db) => _db = db;

    // ObservableCollection avisa a la vista cuando se agregan o quitan elementos
    public ObservableCollection<Escenario> Escenarios { get; } = new();

    private string _resumen = "";
    public string Resumen { get => _resumen; set => SetProperty(ref _resumen, value); }

    // READ
    public async Task CargarAsync()
    {
        var lista = await _db.ObtenerTodosAsync();
        Escenarios.Clear();
        foreach (var e in lista)
            Escenarios.Add(e);

        int viables = lista.Count(e => e.EsViable);
        Resumen = $"{lista.Count} escenarios guardados  ·  {viables} viables  ·  {lista.Count - viables} con riesgo de pérdida";
    }

    // UPDATE: abre el simulador con los datos del escenario (navegación con parámetros)
    public Task EditarAsync(Escenario e) => Shell.Current.GoToAsync($"//simulador?id={e.Id}");

    // DELETE: pide confirmación antes de borrar
    public async Task EliminarAsync(Escenario e)
    {
        bool confirmar = await Shell.Current.DisplayAlertAsync(
            "Eliminar escenario",
            $"¿Seguro que quieres eliminar «{e.Nombre}»? Esta acción no se puede deshacer.",
            "Eliminar", "Cancelar");

        if (!confirmar) return;

        await _db.EliminarAsync(e);
        await CargarAsync();
    }
}
