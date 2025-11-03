using System.Windows.Input;
using Examen1_118270061.Data;
using Examen1_118270061.Models;
using Examen1_118270061.Helpers;
using Microsoft.Maui.Media;
using System.Text.RegularExpressions;


namespace Examen1_118270061.ViewModels;

public class EmpleadoEditViewModel : BindableObject, IQueryAttributable
{
    private readonly EmpleadoRepository _repo;

    public EmpleadoEditViewModel(EmpleadoRepository repo)
    {
        _repo = repo;
        TakePhotoCommand = new Command(async () => await TakePhotoAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    // ---- PROPIEDADES CON NOTIFICACIÓN ----
    private string _pageTitle = "Editando: ";
    public string PageTitle
    {
        get => _pageTitle;
        set { _pageTitle = value; OnPropertyChanged(); }
    }

    private string _id;
    public string Id
    {
        get => _id;
        set { _id = value; OnPropertyChanged(); }
    }

    private string _nombre = string.Empty;
    public string Nombre
    {
        get => _nombre;
        set { _nombre = value; OnPropertyChanged(); }
    }

    private DateTime _fechaIngreso = DateTime.Today;
    public DateTime FechaIngreso
    {
        get => _fechaIngreso;
        set { _fechaIngreso = value; OnPropertyChanged(); }
    }

    private string _puesto = string.Empty;
    public string Puesto
    {
        get => _puesto;
        set { _puesto = value; OnPropertyChanged(); }
    }

    private string _correo = string.Empty;
    public string Correo
    {
        get => _correo;
        set { _correo = value; OnPropertyChanged(); }
    }

    private string _fotoBase64 = string.Empty;
    public string FotoBase64
    {
        get => _fotoBase64;
        set { _fotoBase64 = value; OnPropertyChanged(); OnPropertyChanged(nameof(FotoPreview)); }
    }

    public ImageSource? FotoPreview => ImageBase64Helper.Base64ToImageSource(FotoBase64);

    // ---- COMANDOS ----
    public ICommand TakePhotoCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    // ---- MÉTODOS ----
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

        // Guardar cambios
        var empleado = new Empleado
        {
            Id = this.Id.ToString(),
            Nombre = this.Nombre.Trim(),
            Fecha_Ingreso = this.FechaIngreso,
            Puesto = this.Puesto.Trim(),
            Correo = this.Correo.Trim(),
            Foto = this.FotoBase64
        };

        await _repo.UpdateAsync(empleado);
        await Shell.Current.GoToAsync("..");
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
