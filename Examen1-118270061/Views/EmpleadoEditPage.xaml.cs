using Microsoft.Maui.Controls;
using Examen1_118270061.ViewModels;
using Examen1_118270061.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Examen1_118270061.Views
{
    [QueryProperty(nameof(EmpleadoId), "id")]
    public partial class EmpleadoEditPage : ContentPage
    {
        public int EmpleadoId { get; set; }

        private readonly EmpleadoFormViewModel _vm;

        public EmpleadoEditPage()
        {
            InitializeComponent();
            var app = Application.Current;
            if (app?.Handler?.MauiContext?.Services is IServiceProvider services)
            {
                var repo = services.GetRequiredService<EmpleadoRepository>();
                _vm = new EmpleadoFormViewModel(repo);
                BindingContext = _vm;
            }
            else
            {
                throw new InvalidOperationException("No se pudo obtener el contexto de servicios de Maui. Verifique la inicialización de la aplicación.");
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (EmpleadoId > 0)
                await _vm.LoadForEditAsync(EmpleadoId);
        }
    }
}
