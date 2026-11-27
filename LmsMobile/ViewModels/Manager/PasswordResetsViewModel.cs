using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Manager;

// Pending "forgot password" requests. The manager sets a new password or dismisses the request.
public partial class PasswordResetsViewModel : BaseViewModel
{
    private readonly ApiClient _api;

    public ObservableCollection<PasswordResetRequest> Requests { get; } = new();

    [ObservableProperty] private string resultText = "";

    // Only after the first load, so "no requests" never flashes while loading.
    private bool _loaded;
    public bool HasNoRequests => _loaded && Requests.Count == 0;

    public PasswordResetsViewModel(ApiClient api) => _api = api;

    protected override async Task LoadCoreAsync()
    {
        var list = await _api.GetAsync<List<PasswordResetRequest>>("api/password-resets?status=Pending");

        Requests.Clear();
        foreach (var r in list)
            Requests.Add(r);

        ResultText = list.Count switch
        {
            0 => "",
            1 => "1 person is waiting for a new password",
            _ => $"{list.Count} people are waiting for a new password"
        };
        _loaded = true;
        OnPropertyChanged(nameof(HasNoRequests));
    }

    [RelayCommand]
    private Task SetPasswordAsync(PasswordResetRequest request) =>
        Nav.GoAsync("resetpassword", new Dictionary<string, object> { ["request"] = request });

    [RelayCommand]
    private async Task DismissAsync(PasswordResetRequest request)
    {
        var ok = await Shell.Current.DisplayAlertAsync("Dismiss request?",
            $"{request.DisplayName}'s password will stay the same. Dismiss a request you don't recognise, or one that is no longer needed.",
            "Dismiss", "Cancel");
        if (!ok) return;

        await RunAsync(() => _api.PutAsync<PasswordResetRequest>(
            $"api/password-resets/{request.PasswordResetRequestId}/dismiss", new { }));

        // Reload either way: another manager may have handled it meanwhile (the API then answers 409).
        var error = ErrorMessage;
        await LoadAsync();
        if (error is not null) ErrorMessage = error;
    }
}
