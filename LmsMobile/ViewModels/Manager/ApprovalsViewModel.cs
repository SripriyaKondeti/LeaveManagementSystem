using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Manager;

public partial class ApprovalsViewModel : BaseViewModel
{
    private readonly ApiClient _api;
    private List<LeaveRequest> _all = new();

    public ObservableCollection<LeaveRequest> Pending { get; } = new();

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasFilters))] private string searchText = "";

    // Optional date filter: shows requests with any leave day inside the range.
    // Starts a month back so older requests still waiting for a decision are not hidden.
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasFilters))] private bool useDateRange;
    [ObservableProperty] private DateTime rangeFrom = DateTime.Today.AddMonths(-1);
    [ObservableProperty] private DateTime rangeTo = DateTime.Today.AddMonths(1);
    [ObservableProperty] private string resultText = "";

    public bool HasFilters => UseDateRange || !string.IsNullOrWhiteSpace(SearchText);

    public ApprovalsViewModel(ApiClient api) => _api = api;

    protected override async Task LoadCoreAsync()
    {
        var leavesTask = _api.GetAsync<List<LeaveRequest>>("api/leaves?status=Pending");
        var employeesTask = _api.GetAsync<List<Employee>>("api/employees");
        var typesTask = _api.GetAsync<List<LeaveType>>("api/leavetypes");
        await Task.WhenAll(leavesTask, employeesTask, typesTask);

        var names = employeesTask.Result.ToDictionary(e => e.EmployeeId, e => e.Name);
        var types = typesTask.Result.ToDictionary(t => t.LeaveTypeId, t => t.LeaveTypeName);

        foreach (var l in leavesTask.Result)
        {
            l.EmployeeName = names.GetValueOrDefault(l.EmployeeId, $"Employee #{l.EmployeeId}");
            l.LeaveTypeName = types.GetValueOrDefault(l.LeaveTypeId, "Leave");
        }

        _all = leavesTask.Result.OrderBy(l => l.FromDate).ToList();
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnUseDateRangeChanged(bool value) => ApplyFilter();

    partial void OnRangeFromChanged(DateTime value)
    {
        if (RangeTo.Date < value.Date) RangeTo = value; // keep From <= To
        ApplyFilter();
    }

    partial void OnRangeToChanged(DateTime value)
    {
        if (value.Date < RangeFrom.Date) RangeFrom = value;
        ApplyFilter();
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = "";
        UseDateRange = false;
    }

    private void ApplyFilter()
    {
        IEnumerable<LeaveRequest> q = _all.Where(l => l.Matches(SearchText));

        if (UseDateRange)
            q = q.Where(l => l.FromDate.Date <= RangeTo.Date && l.ToDate.Date >= RangeFrom.Date);

        Pending.Clear();
        foreach (var l in q)
            Pending.Add(l);

        ResultText = Pending.Count == _all.Count
            ? $"{_all.Count} pending {(_all.Count == 1 ? "request" : "requests")}"
            : $"Showing {Pending.Count} of {_all.Count} pending requests";
    }

    [RelayCommand] private Task ApproveAsync(LeaveRequest request) => DecideAsync(request, "approve");
    [RelayCommand] private Task RejectAsync(LeaveRequest request) => DecideAsync(request, "reject");

    private async Task DecideAsync(LeaveRequest request, string action)
    {
        var approving = action == "approve";
        var comments = await Shell.Current.DisplayPromptAsync(
            approving ? "Approve leave" : "Reject leave",
            $"{request.EmployeeName}: {request.LeaveTypeName}, {request.DateRange}",
            approving ? "Approve" : "Reject",
            "Cancel",
            approving ? "Comments (optional)" : "Reason for rejection (optional)");
        if (comments is null) return; // Cancel tapped

        await RunAsync(() => _api.PutAsync<LeaveRequest>(
            $"api/leaves/{request.LeaveRequestId}/{action}",
            new LeaveAction { Comments = string.IsNullOrWhiteSpace(comments) ? null : comments.Trim() }));

        // Reload either way: on 409 another manager may already have decided this request.
        var error = ErrorMessage;
        await LoadAsync();
        if (error is not null) ErrorMessage = error;
    }
}
