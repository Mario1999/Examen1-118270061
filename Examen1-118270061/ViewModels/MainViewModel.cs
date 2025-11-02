using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Examen1_118270061.Data;
using Examen1_118270061.Models;
using Microsoft.Maui.Controls;

namespace Examen1_118270061.ViewModels
{
    // Haz la clase pública y agrega un constructor sin parámetros público
    public class MainViewModel : BindableObject
    {
        private readonly EmpleadoRepository _repo;

        public ObservableCollection<Empleado> Empleados { get; } = new();

        private bool _isRefreshing;
        public bool IsRefreshing
        {
            get => _isRefreshing;
            set { _isRefreshing = value; OnPropertyChanged(); }
        }

        public ICommand RefreshCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand SelectCommand { get; }

        public MainViewModel()
        {
            // Proporciona el parámetro dbPath requerido por el constructor de EmpleadoRepository
            var dbPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "empleados.db3"
            );
            _repo = new EmpleadoRepository(dbPath);

            RefreshCommand = new Command(async () => await LoadAsync());
            AddCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Examen1_118270061.Views.EmpleadoFormPage)));
            SelectCommand = new Command<Empleado>(async (e) =>
            {
                if (e == null) return;
                await Shell.Current.GoToAsync($"{nameof(Examen1_118270061.Views.EmpleadoEditPage)}?id={e.Id}");
            });
        }

        public MainViewModel(EmpleadoRepository repo)
        {
            _repo = repo;
            RefreshCommand = new Command(async () => await LoadAsync());
            AddCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Examen1_118270061.Views.EmpleadoFormPage)));
            SelectCommand = new Command<Empleado>(async (e) =>
            {
                if (e == null) return;
                await Shell.Current.GoToAsync($"{nameof(Examen1_118270061.Views.EmpleadoEditPage)}?id={e.Id}");
            });
        }

        public async Task LoadAsync()
        {
            IsRefreshing = true;
            Empleados.Clear();
            var list = await _repo.GetAllAsync();
            foreach (var e in list)
                Empleados.Add(e);
            IsRefreshing = false;
        }
    }
}
