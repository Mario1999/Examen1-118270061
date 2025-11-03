using Microsoft.Maui.Controls;
using Examen1_118270061.ViewModels;
using Examen1_118270061.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Examen1_118270061.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
      
            // Solución: Comprobar nulos antes de acceder a Handler y MauiContext
            EmpleadoRepository? repo = null;
            var app = Application.Current;
            if (app?.Handler?.MauiContext?.Services != null)
            {
                repo = app.Handler.MauiContext.Services.GetRequiredService<EmpleadoRepository>();
            }
            else
            {
                throw new InvalidOperationException("No se pudo obtener el servicio EmpleadoRepository porque Handler o MauiContext es null.");
            }

            BindingContext = new MainViewModel(repo);

            // Botón "Agregar" del encabezado
            var headerFrame = this.Content as Grid;
            var frame = headerFrame?.Children[0] as Frame;
            var headerGrid = frame?.Content as Grid;
            var addButton = headerGrid?.Children[1] as Button;
            if (addButton != null)
                addButton.Command = (BindingContext as MainViewModel)?.AddCommand;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is MainViewModel vm)
                await vm.LoadAsync();
        }


    }
}
