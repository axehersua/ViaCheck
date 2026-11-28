using ViaCheck.Models;
using ViaCheck.ViewModels;

namespace ViaCheck.Views;

public partial class EscenariosPage : ContentPage
{
    private readonly EscenariosViewModel _vm;

    public EscenariosPage(EscenariosViewModel viewModel)
    {
        InitializeComponent();
        _vm = viewModel;
        BindingContext = _vm;
    }

    // READ: recarga la lista cada vez que se abre la pestaña
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.CargarAsync();
    }

    private async void Editar_Clicked(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Escenario escenario)
            await _vm.EditarAsync(escenario);
    }

    private async void Eliminar_Clicked(object? sender, EventArgs e)
    {
        if ((sender as BindableObject)?.BindingContext is Escenario escenario)
            await _vm.EliminarAsync(escenario);
    }
}
