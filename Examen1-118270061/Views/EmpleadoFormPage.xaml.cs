using Examen1_118270061.ViewModels;

namespace Examen1_118270061.Views;

public partial class EmpleadoFormPage : ContentPage
{
    public EmpleadoFormPage()
    {
        InitializeComponent();
        var vm = Application.Current?.Handler?.MauiContext?.Services?.GetService<EmpleadoFormViewModel>();
        BindingContext = vm!;
    }

    // opcional: constructor con inyección
    public EmpleadoFormPage(EmpleadoFormViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
