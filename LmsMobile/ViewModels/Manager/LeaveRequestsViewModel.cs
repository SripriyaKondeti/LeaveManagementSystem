using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Manager;

// Read-only list of decided requests, opened from the Approved / Rejected cards on Home.
[QueryProperty(nameof(Status), "status")]
public partial class LeaveRequestsViewModel : BaseViewModel
{
    private readonly ApiClient _api;
    private List<LeaveRequest> _all = new();

    public ObservableCollection<LeaveRequest> Requests { get; } = new();

    [ObservableProperty, NotifyPropertyChangedFor(nameof(PageTitle)), NotifyPropertyChangedFor(nameof(EmptyText))]
    private string status = "Approved";

    [ObservableProperty] private string searchText = "";

    public string PageTitle => $"{Status} Requests";
    public string EmptyText => $"No {Status.ToLowerInvariant()} requests found.";

    public LeaveRequestsViewModel(ApiClient api) => _api = api;

    protected override async Task LoadCoreAsync()
    {
        var leavesTask = _api.GetAsync<List<LeaveRequest>>($"api/leaves?status={Uri.EscapeDataString(Status)}");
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

        _all = leavesTask.Result.OrderByDescending(l => l.FromDate).ToList();
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        Requests.Clear();
        foreach (var l in _all.Where(l => l.Matches(SearchText)))
            Requests.Add(l);
    }
}
