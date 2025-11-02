using SQLite;
using System;

namespace Examen1_118270061.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public DateTime Fecha_Ingreso { get; set; }

        public string Puesto { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Foto { get; set; } = string.Empty;

        public Empleado() { }
    }
}
