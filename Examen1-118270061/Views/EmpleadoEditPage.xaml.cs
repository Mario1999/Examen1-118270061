using Examen1_118270061.ViewModels;

namespace Examen1_118270061.Views;

public partial class EmpleadoEditPage : ContentPage
{
    public EmpleadoEditPage()
    {
        InitializeComponent();
        var vm = Application.Current?.Handler?.MauiContext?.Services?.GetService<EmpleadoEditViewModel>();
        BindingContext = vm!;
    }

    // opcional: inyección directa
    public EmpleadoEditPage(EmpleadoEditViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
