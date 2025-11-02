
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Examen1_118270061.Data;
using System.IO;

namespace Examen1_118270061
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    // Opcional: fuentes
                    // fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "empleados.db3");
            builder.Services.AddSingleton(new EmpleadoRepository(dbPath));

            // Registro de páginas para inyección de dependencias
            builder.Services.AddTransient<Views.MainPage>();
            builder.Services.AddTransient<Views.EmpleadoFormPage>();
            builder.Services.AddTransient<Views.EmpleadoEditPage>();

            return builder.Build();
        }
    }
}
