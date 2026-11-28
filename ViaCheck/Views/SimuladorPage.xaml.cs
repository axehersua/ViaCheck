using ViaCheck.ViewModels;

namespace ViaCheck.Views;

public partial class SimuladorPage : ContentPage
{
    // MVVM: la página solo conecta la vista con su ViewModel
    public SimuladorPage(SimuladorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
