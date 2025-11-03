using Examen1_118270061.Data;
using Examen1_118270061.ViewModels;
using Examen1_118270061.Views;

namespace Examen1_118270061;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Repositorio (DB)
        builder.Services.AddSingleton<EmpleadoRepository>();

        // ViewModels
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<EmpleadoFormViewModel>(); // agregar
        builder.Services.AddTransient<EmpleadoEditViewModel>(); // editar

        // Pages (opcional, pero útil si luego navegas con DI)
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<EmpleadoFormPage>();
        builder.Services.AddTransient<EmpleadoEditPage>();

        return builder.Build();
    }
}
