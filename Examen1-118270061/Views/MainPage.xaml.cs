using Examen1_118270061.ViewModels;

namespace Examen1_118270061.Views;

public partial class MainPage : ContentPage
{
    private MainViewModel Vm => (MainViewModel)BindingContext;

    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Vm.LoadAsync();
    }
    public Task RefreshAsync() => Vm.LoadAsync();
  
}
