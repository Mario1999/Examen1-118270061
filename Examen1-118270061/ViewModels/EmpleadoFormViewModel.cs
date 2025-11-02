using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;
using Examen1_118270061.Data;
using Examen1_118270061.Models;
using Microsoft.Maui.Controls;
using Examen1_118270061.Helpers;

namespace Examen1_118270061.ViewModels
{
    public class EmpleadoFormViewModel : BindableObject, IQueryAttributable
    {
        private readonly EmpleadoRepository _repo;

        public EmpleadoFormViewModel(EmpleadoRepository repo)
        {
            _repo = repo;
            PickPhotoCommand = new Command(async () => await PickPhotoAsync());
            SaveCommand = new Command(async () => await SaveAsync());
            CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
        }

        private int _id;
        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }

        private string _nombre = string.Empty;
        public string Nombre { get => _nombre; set { _nombre = value; OnPropertyChanged(); } }

        private DateTime _fechaIngreso = DateTime.Today;
        public DateTime FechaIngreso { get => _fechaIngreso; set { _fechaIngreso = value; OnPropertyChanged(); } }

        private string _puesto = string.Empty;
        public string Puesto { get => _puesto; set { _puesto = value; OnPropertyChanged(); } }

        private string _correo = string.Empty;
        public string Correo { get => _correo; set { _correo = value; OnPropertyChanged(); } }

        private string _fotoBase64 = string.Empty;
        public string FotoBase64
        {
            get => _fotoBase64;
            set { _fotoBase64 = value; OnPropertyChanged(); OnPropertyChanged(nameof(FotoPreview)); }
        }

        public ImageSource? FotoPreview => ImageBase64Helper.Base64ToImageSource(FotoBase64);

        public ICommand PickPhotoCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public async Task LoadForEditAsync(int id)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return;

            Id = e.Id;
            Nombre = e.Nombre;
            FechaIngreso = e.Fecha_Ingreso;
            Puesto = e.Puesto;
            Correo = e.Correo;
            FotoBase64 = e.Foto;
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

        private async Task SaveAsync()
        {
            if (!Validate())
            {
                var mainPage = Application.Current?.MainPage;
                if (mainPage != null)
                {
                    await mainPage.DisplayAlert("Validación", "Revisa los campos obligatorios (correo válido, fecha de ingreso no futura y foto).", "OK");
                }
                return;
            }

            var empleado = new Empleado
            {
                Id = Id,
                Nombre = Nombre.Trim(),
                Fecha_Ingreso = FechaIngreso,
                Puesto = Puesto.Trim(),
                Correo = Correo.Trim(),
                Foto = FotoBase64
            };

            if (Id == 0) await _repo.InsertAsync(empleado);
            else await _repo.UpdateAsync(empleado);

            await Shell.Current.GoToAsync("..");
        }

        private async Task PickPhotoAsync()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions { Title = "Selecciona la foto del empleado" });
                if (result == null) return;

                using var stream = await result.OpenReadAsync();
                using var ms = new System.IO.MemoryStream();
                await stream.CopyToAsync(ms);
                FotoBase64 = ImageBase64Helper.ImageFileToBase64(ms.ToArray());
            }
            catch (Exception ex)
            {
                var mainPage = Application.Current?.MainPage;
                if (mainPage != null)
                {
                    await mainPage.DisplayAlert("Fotos", $"No se pudo seleccionar la foto: {ex.Message}", "OK");
                }
                // Opcional: podrías manejar el caso donde MainPage es null si lo deseas
            }
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("id", out var idObj) && int.TryParse(idObj?.ToString(), out var id))
                await LoadForEditAsync(id);
        }
    }
}
