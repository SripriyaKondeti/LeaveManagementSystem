using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Staff;

// All of the employee's requests are loaded once; every filter is applied on the device.
public partial class MyRequestsViewModel : BaseViewModel, IQueryAttributable
{
    private const string AllTypes = "All leave types";

    private readonly ApiClient _api;
    private List<LeaveRequest> _all = new();

    public ObservableCollection<LeaveRequest> Requests { get; } = new();
    public List<string> Statuses { get; } = new() { "All", "Pending", "Approved", "Rejected", "Withdrawn" };
    public ObservableCollection<string> LeaveTypeOptions { get; } = new() { AllTypes };
    public List<string> SortOptions { get; } = new() { "Newest first", "Oldest first", "Leave date" };

    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string selectedStatus = "All";
    [ObservableProperty] private string selectedLeaveType = AllTypes;
    [ObservableProperty] private string selectedSort = "Newest first";
    [ObservableProperty] private bool useDateRange;
    [ObservableProperty] private DateTime rangeFrom = DateTime.Today.AddMonths(-1);
    [ObservableProperty] private DateTime rangeTo = DateTime.Today.AddMonths(1);
    [ObservableProperty] private string resultText = "";

    public MyRequestsViewModel(ApiClient api) => _api = api;

    // True while the status filter was set by a link (the Home "waiting for approval" card),
    // not by the user. Such a filter only applies to that one visit.
    private bool _filterFromLink;

    // "//myrequests?status=Pending" from the Home card pre-selects the status.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("status", out var status) && Statuses.Contains(status?.ToString() ?? ""))
        {
            ClearFilters();
            SelectedStatus = status!.ToString()!;
            _filterFromLink = SelectedStatus != "All";
        }
        query.Clear();
    }

    // Called when the page is left. Opening My Requests from its tab next time shows all requests again.
    public void ResetLinkFilter()
    {
        if (!_filterFromLink) return;
        _filterFromLink = false;
        ClearFilters();
    }

    protected override async Task LoadCoreAsync()
    {
        var leavesTask = _api.GetAsync<List<LeaveRequest>>("api/leaves");
        var typesTask = _api.GetAsync<List<LeaveType>>("api/leavetypes");
        await Task.WhenAll(leavesTask, typesTask);

        var typeNames = typesTask.Result.ToDictionary(t => t.LeaveTypeId, t => t.LeaveTypeName);
        foreach (var l in leavesTask.Result)
            l.LeaveTypeName = typeNames.GetValueOrDefault(l.LeaveTypeId, "Leave");
        _all = leavesTask.Result;

        // Only offer leave types the employee actually has requests for.
        var previous = SelectedLeaveType;
        LeaveTypeOptions.Clear();
        LeaveTypeOptions.Add(AllTypes);
        foreach (var name in _all.Select(l => l.LeaveTypeName).Distinct().OrderBy(n => n))
            LeaveTypeOptions.Add(name);
        SelectedLeaveType = LeaveTypeOptions.Contains(previous) ? previous : AllTypes;

        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnSelectedStatusChanged(string value) => ApplyFilter();
    partial void OnSelectedLeaveTypeChanged(string value) => ApplyFilter();
    partial void OnSelectedSortChanged(string value) => ApplyFilter();
    partial void OnUseDateRangeChanged(bool value) => ApplyFilter();
    partial void OnRangeFromChanged(DateTime value)
    {
        if (RangeTo.Date < value.Date) RangeTo = value;
        ApplyFilter();
    }
    partial void OnRangeToChanged(DateTime value)
    {
        if (value.Date < RangeFrom.Date) RangeFrom = value;
        ApplyFilter();
    }

    // Withdraw one of my pending requests (after confirming). The list reloads either way,
    // because a manager may have decided on it in the meantime (the API then answers 409).
    [RelayCommand]
    private async Task WithdrawAsync(LeaveRequest request)
    {
        if (!request.CanWithdraw) return;

        var ok = await Shell.Current.DisplayAlertAsync("Withdraw leave request?",
            $"{request.LeaveTypeName}, {request.DateRange}.\nYour manager will no longer see it for approval.",
            "Withdraw", "Keep");
        if (!ok) return;

        var withdrawn = false;
        await RunAsync(async () =>
        {
            await _api.PutAsync<LeaveRequest>($"api/leaves/{request.LeaveRequestId}/withdraw", new { });
            withdrawn = true;
        });

        var error = ErrorMessage;
        await LoadAsync();
        if (error is not null) ErrorMessage = error;
        else if (withdrawn)
        {
            try { SemanticScreenReader.Default.Announce("Leave request withdrawn."); }
            catch (Exception) { /* Not supported on every platform. */ }
        }
    }

    [RelayCommand]
    private void ClearFilters()
    {
        SearchText = "";
        SelectedStatus = "All";
        SelectedLeaveType = AllTypes;
        SelectedSort = "Newest first";
        UseDateRange = false;
    }

    private void ApplyFilter()
    {
        IEnumerable<LeaveRequest> q = _all.Where(l => l.Matches(SearchText));

        if (SelectedStatus is { Length: > 0 } and not "All")
            q = q.Where(l => string.Equals(l.Status, SelectedStatus, StringComparison.OrdinalIgnoreCase));

        if (SelectedLeaveType is { Length: > 0 } and not AllTypes)
            q = q.Where(l => l.LeaveTypeName == SelectedLeaveType);

        // A request is shown when any of its days fall inside the chosen range.
        if (UseDateRange)
            q = q.Where(l => l.FromDate.Date <= RangeTo.Date && l.ToDate.Date >= RangeFrom.Date);

        q = SelectedSort switch
        {
            "Oldest first" => q.OrderBy(l => l.AppliedDate),
            "Leave date" => q.OrderBy(l => l.FromDate),
            _ => q.OrderByDescending(l => l.AppliedDate)
        };

        Requests.Clear();
        foreach (var l in q)
        {
            l.IsAlternate = Requests.Count % 2 == 1;
            Requests.Add(l);
        }

        ResultText = $"Showing {Requests.Count} of {_all.Count} requests";
        OnPropertyChanged(nameof(HasNoRequests));
        OnPropertyChanged(nameof(HasFilters));
    }

    public bool HasNoRequests => Requests.Count == 0;

    // "Clear filters" is only shown when something is actually filtered or re-sorted.
    public bool HasFilters => !string.IsNullOrWhiteSpace(SearchText) || SelectedStatus != "All"
        || SelectedLeaveType != AllTypes || SelectedSort != "Newest first" || UseDateRange;
}
