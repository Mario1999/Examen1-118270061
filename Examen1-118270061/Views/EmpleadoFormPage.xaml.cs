using Microsoft.Maui.Controls;
using Examen1_118270061.ViewModels;
using Examen1_118270061.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Examen1_118270061.Views
{
    public partial class EmpleadoFormPage : ContentPage
    {
        public EmpleadoFormPage()
        {
            // Solución: Llama a InitializeComponent() como método de instancia, no estático

            var app = Application.Current;
            var handler = app?.Handler;
            var mauiContext = handler?.MauiContext;
            var services = mauiContext?.Services;

            if (services != null)
            {
                var repo = services.GetRequiredService<EmpleadoRepository>();
                BindingContext = new EmpleadoFormViewModel(repo);
            }
            else
            {
                throw new InvalidOperationException("No se pudo obtener el servicio EmpleadoRepository porque Services es null.");
            }
        }
    }
}
