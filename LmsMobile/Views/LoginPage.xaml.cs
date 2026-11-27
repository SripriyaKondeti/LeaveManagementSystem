using LmsMobile.ViewModels;

namespace LmsMobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _vm;

    public LoginPage(LoginViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;

        // Loaded fires after the Shell has finished building, so navigating from here cannot collide with startup.
        Loaded += async (_, _) => await _vm.TryAutoLoginAsync();
    }

    // Enter in Username moves to Password instead of doing nothing.
    private void OnUsernameCompleted(object? sender, EventArgs e) => PasswordEntry.Focus();

    // Opens the Forgot password screen with the username already filled in.
    private async void OnForgotPasswordClicked(object? sender, EventArgs e) =>
        await Services.Nav.GoAsync($"forgotpassword?username={Uri.EscapeDataString(_vm.Username.Trim())}");
}
