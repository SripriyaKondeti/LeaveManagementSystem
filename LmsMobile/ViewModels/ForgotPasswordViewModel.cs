using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Services;

namespace LmsMobile.ViewModels;

// Sends a "forgot password" request to the managers. A manager sets a new password and shares it.
public partial class ForgotPasswordViewModel : BaseViewModel, IQueryAttributable
{
    private readonly ApiClient _api;

    [ObservableProperty] private string username = "";
    [ObservableProperty] private string note = "";

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsForm))]
    private bool isSent;

    public bool IsForm => !IsSent;

    public ForgotPasswordViewModel(ApiClient api) => _api = api;

    // "forgotpassword?username=priya" carries over what was typed on Sign In.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("username", out var value) && value?.ToString() is { Length: > 0 } name)
            Username = Uri.UnescapeDataString(name);
        query.Clear();
    }

    [RelayCommand]
    private Task SendAsync() => RunAsync(async () =>
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "Enter your username.";
            return;
        }

        await _api.PostAsync<object>("api/auth/forgot-password", new
        {
            Username = Username.Trim(),
            Note = string.IsNullOrWhiteSpace(Note) ? null : Note.Trim()
        });

        IsSent = true;
        try { SemanticScreenReader.Default.Announce("Request sent to your manager."); }
        catch (Exception) { /* Not supported on every platform. */ }
    });

    [RelayCommand]
    private Task BackToSignInAsync() => Nav.GoAsync("..");
}
