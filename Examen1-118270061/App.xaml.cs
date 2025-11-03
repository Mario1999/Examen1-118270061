using Examen1_118270061.Data;

namespace Examen1_118270061;

public partial class App : Application
{
    public App(EmpleadoRepository repo)
    {
        InitializeComponent();
        MainPage = new AppShell();
        Task.Run(async () => await repo.InitAsync());
    }
}
