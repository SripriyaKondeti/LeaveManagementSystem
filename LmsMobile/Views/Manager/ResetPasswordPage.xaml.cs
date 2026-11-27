using LmsMobile.ViewModels.Manager;

namespace LmsMobile.Views.Manager;

public partial class ResetPasswordPage : ContentPage
{
    private readonly ResetPasswordViewModel _vm;

    public ResetPasswordPage(ResetPasswordViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    private void OnShowPasswordLabelTapped(object? sender, TappedEventArgs e) => _vm.ShowPassword = !_vm.ShowPassword;
}
