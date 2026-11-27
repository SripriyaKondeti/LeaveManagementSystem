using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Manager;

public partial class ManagerHomeViewModel : BaseViewModel
{
    private readonly ApiClient _api;

    [ObservableProperty] private LeaveSummary? summary;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasPasswordResets), nameof(PasswordResetsText))]
    private int passwordResetCount;

    // The card only appears when someone is locked out.
    public bool HasPasswordResets => PasswordResetCount > 0;
    public string PasswordResetsText => PasswordResetCount == 1
        ? "1 password reset request"
        : $"{PasswordResetCount} password reset requests";

    public string Greeting { get; }

    public ManagerHomeViewModel(ApiClient api, SessionService session)
    {
        _api = api;
        Greeting = session.DisplayName is { } name ? $"Hello, {name}" : "Hello";
    }

    protected override async Task LoadCoreAsync()
    {
        var summaryTask = _api.GetAsync<LeaveSummary>("api/dashboard/leave-summary");
        var resetsTask = _api.GetAsync<List<PasswordResetRequest>>("api/password-resets?status=Pending");
        await Task.WhenAll(summaryTask, resetsTask);
        Summary = summaryTask.Result;
        PasswordResetCount = resetsTask.Result.Count;
    }

    [RelayCommand] private Task OpenApprovalsAsync() => Nav.GoAsync("//approvals");
    [RelayCommand] private Task OpenTeamAsync() => Nav.GoAsync("//team");
    [RelayCommand] private Task OpenApprovedAsync() => Nav.GoAsync("leaverequests?status=Approved");
    [RelayCommand] private Task OpenPasswordResetsAsync() => Nav.GoAsync("passwordresets");
    [RelayCommand] private Task OpenRejectedAsync() => Nav.GoAsync("leaverequests?status=Rejected");
}
