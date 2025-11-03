using System.Collections.ObjectModel;
using System.Windows.Input;
using Examen1_118270061.Data;
using Examen1_118270061.Models;

namespace Examen1_118270061.ViewModels;

public class MainViewModel : BindableObject
{
    private readonly EmpleadoRepository _repo;

    public MainViewModel(EmpleadoRepository repo)
    {
        _repo = repo;
        Empleados = new ObservableCollection<Empleado>();

        LoadCommand = new Command(async () => await LoadAsync());
        AddCommand = new Command(async () =>
      await Shell.Current.GoToAsync(nameof(Views.EmpleadoFormPage)));

        EditCommand = new Command<Empleado>(async e =>
        {
            if (e == null) return;
            await Shell.Current.GoToAsync($"{nameof(Views.EmpleadoEditPage)}?id={e.Id}");
        });


        // Aquí: recibe el objeto Empleado
        DeleteCommand = new Command<Empleado>(async e => await DeleteAsync(e));
    }



    public ObservableCollection<Empleado> Empleados { get; }

    public ICommand LoadCommand { get; }
    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }

    public async Task LoadAsync()
    {
        Empleados.Clear();
        var list = await _repo.GetAllAsync();
        foreach (var e in list) Empleados.Add(e);
    }

    private async Task DeleteAsync(Empleado e)
    {
        if (e == null) return;

        bool confirm = await Application.Current.MainPage.DisplayAlert(
            "Confirmar", $"¿Eliminar a {e.Nombre}?", "Sí", "No");

        if (!confirm) return;

        await _repo.DeleteByIdAsync(e.Id);
        await LoadAsync();
    }
    private async Task EditAsync(Empleado e)
    {
        if (e == null) return;
        await Shell.Current.GoToAsync($"{nameof(Views.EmpleadoFormPage)}?id={e.Id}");
    }
}
