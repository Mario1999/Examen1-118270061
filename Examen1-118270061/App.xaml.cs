using Microsoft.Maui.Controls;
using Examen1_118270061.Data;
using System.Threading.Tasks;

namespace Examen1_118270061
{
    public partial class App : Application
    {
        public App(EmpleadoRepository repo)
        {
            MainPage = new AppShell();
            Task.Run(async () => await repo.InitAsync());
        }
    }
}
