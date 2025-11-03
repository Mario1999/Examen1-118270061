using Examen1_118270061.Views;

namespace Examen1_118270061;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(EmpleadoFormPage), typeof(EmpleadoFormPage));
        Routing.RegisterRoute(nameof(EmpleadoEditPage), typeof(EmpleadoEditPage));
    }
}