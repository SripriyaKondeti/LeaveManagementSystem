using LmsMobile.ViewModels.Manager;

namespace LmsMobile.Views.Manager;

public partial class PasswordResetsPage : ContentPage
{
    private readonly PasswordResetsViewModel _vm;

    public PasswordResetsPage(PasswordResetsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    // Reloads when coming back from setting a password, so handled requests disappear.
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
