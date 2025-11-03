using SQLite;
using Examen1_118270061.Helpers;

namespace Examen1_118270061.Models;

public class Empleado
{
    [PrimaryKey]
    [MaxLength(14)]
    public string Id { get; set; } = string.Empty;

    [MaxLength(100), NotNull]
    public string Nombre { get; set; } = string.Empty;

    [NotNull]
    public DateTime Fecha_Ingreso { get; set; } = DateTime.Today;

    [MaxLength(100), NotNull]
    public string Puesto { get; set; } = string.Empty;

    [MaxLength(150), NotNull]
    public string Correo { get; set; } = string.Empty;

    [NotNull]
    public string Foto { get; set; } = string.Empty;

    [Ignore]
    public ImageSource? FotoPreview => ImageBase64Helper.Base64ToImageSource(Foto);
}

