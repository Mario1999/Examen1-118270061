using System;
using Microsoft.Maui.Controls;
using Examen1_118270061.ViewModels;
using Examen1_118270061.Data;


namespace Examen1_118270061.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage(EmpleadoRepository repo)
        {
            InitializeComponent();
            BindingContext = new MainViewModel(repo);

            // Usar el evento Appearing en lugar de override OnAppearing para evitar duplicados.
            Appearing += MainPage_Appearing;
        }

        private async void MainPage_Appearing(object? sender, EventArgs e)
        {
            if (BindingContext is MainViewModel vm)
            {
                await vm.LoadAsync();
            }
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            // Quitar el handler para evitar fugas si la página se reutiliza.
            Appearing -= MainPage_Appearing;
        }
    }
}
