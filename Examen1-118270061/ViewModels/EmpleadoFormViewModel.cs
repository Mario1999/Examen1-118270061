using System.Text.RegularExpressions;
using System.Windows.Input;
using Examen1_118270061.Data;
using Examen1_118270061.Models;
using Examen1_118270061.Helpers;
using Microsoft.Maui.Media;

namespace Examen1_118270061.ViewModels;

public class EmpleadoFormViewModel : BindableObject, IQueryAttributable
{
    private string _pageTitle = "Registrando Empleado";
    public string PageTitle
    {
        get => _pageTitle;
        set { _pageTitle = value; OnPropertyChanged(); }
    }
    private readonly EmpleadoRepository _repo;

    public EmpleadoFormViewModel(EmpleadoRepository repo)
    {
        _repo = repo;
        TakePhotoCommand = new Command(async () => await TakePhotoAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public string Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaIngreso { get; set; } = DateTime.Today;
    public string Puesto { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string FotoBase64 { get; set; } = string.Empty;

    public ImageSource? FotoPreview => ImageBase64Helper.Base64ToImageSource(FotoBase64);

    public ICommand TakePhotoCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public async Task LoadForEditAsync(string id)
    {
        var e = await _repo.GetByIdAsync(id);
        if (e == null) return;

        Id = e.Id;
        Nombre = e.Nombre;
        FechaIngreso = e.Fecha_Ingreso;
        Puesto = e.Puesto;
        Correo = e.Correo;
        FotoBase64 = e.Foto;

        PageTitle = $"Editando empleado \"{Nombre}\"";

        OnPropertyChanged(nameof(Nombre));
        OnPropertyChanged(nameof(FechaIngreso));
        OnPropertyChanged(nameof(Puesto));
        OnPropertyChanged(nameof(Correo));
        OnPropertyChanged(nameof(FotoBase64));
        OnPropertyChanged(nameof(FotoPreview));
    }

    private async Task SaveAsync()
    {
        // Validar ID
        // Validar ID
        // Validar ID
        if (string.IsNullOrWhiteSpace(Id))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "El campo ID no puede estar vacío.", "OK");
            return;
        }

        // Validar que solo tenga dígitos
        if (!Id.All(char.IsDigit))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "El ID solo debe contener números.", "OK");
            return;
        }

        // Validar longitud
        if (Id.Length < 13 || Id.Length > 14)
        {
            await Application.Current.MainPage.DisplayAlert("Error", "El ID debe tener entre 13 y 14 dígitos.", "OK");
            return;
        }



        // Validar Nombre
        if (string.IsNullOrWhiteSpace(Nombre))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "El campo Nombre no puede estar vacío.", "OK");
            return;
        }

        // Validar Puesto
        if (string.IsNullOrWhiteSpace(Puesto))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe seleccionar un Cargo.", "OK");
            return;
        }

        // Validar Correo
        if (string.IsNullOrWhiteSpace(Correo))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "El campo Correo no puede estar vacío.", "OK");
            return;
        }
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        if (!emailRegex.IsMatch(Correo))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "El correo electrónico no es válido.", "OK");
            return;
        }

        // Validar Foto
        if (string.IsNullOrWhiteSpace(FotoBase64))
        {
            await Application.Current.MainPage.DisplayAlert("Error", "Debe tomar o seleccionar una foto.", "OK");
            return;
        }

        // Si todo está correcto, guardar
        var empleado = new Empleado
        {
            Id = this.Id,
            Nombre = this.Nombre.Trim(),
            Fecha_Ingreso = this.FechaIngreso,
            Puesto = this.Puesto.Trim(),
            Correo = this.Correo.Trim(),
            Foto = this.FotoBase64
        };

        await _repo.InsertAsync(empleado);
        await Shell.Current.GoToAsync("..");
    }



    private bool Validate()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) return false;
        if (string.IsNullOrWhiteSpace(Puesto)) return false;
        if (string.IsNullOrWhiteSpace(Correo)) return false;
        var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        if (!emailRegex.IsMatch(Correo)) return false;
        if (FechaIngreso > DateTime.Today) return false;
        if (string.IsNullOrWhiteSpace(FotoBase64)) return false;
        return true;
    }

    private async Task TakePhotoAsync()
    {
        var result = await MediaPicker.CapturePhotoAsync();
        if (result != null)
        {
            using var stream = await result.OpenReadAsync();
            using var ms = new MemoryStream();
            await stream.CopyToAsync(ms);
            FotoBase64 = ImageBase64Helper.ImageFileToBase64(ms.ToArray());
            OnPropertyChanged(nameof(FotoBase64));
            OnPropertyChanged(nameof(FotoPreview));
        }
    }

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var idObj))
        {
            var idStr = idObj?.ToString();
            if (!string.IsNullOrEmpty(idStr))
            {
                await LoadForEditAsync(idStr);
            }
        }
    }



}
