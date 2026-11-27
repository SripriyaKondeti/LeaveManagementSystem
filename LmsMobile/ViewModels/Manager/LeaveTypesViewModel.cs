using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Manager;

public partial class LeaveTypesViewModel : BaseViewModel
{
    private readonly ApiClient _api;

    private List<LeaveType> _all = new();

    public ObservableCollection<LeaveType> LeaveTypes { get; } = new();
    public List<string> Filters { get; } = new() { "All", "Active", "Inactive" };

    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string selectedFilter = "All";

    public LeaveTypesViewModel(ApiClient api) => _api = api;

    protected override async Task LoadCoreAsync()
    {
        var types = await _api.GetAsync<List<LeaveType>>("api/leavetypes");
        _all = types.OrderByDescending(t => t.IsActive).ThenBy(t => t.LeaveTypeName).ToList();
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnSelectedFilterChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var q = SearchText?.Trim() ?? "";
        var matches = _all.Where(t =>
            (q.Length == 0 || t.LeaveTypeName.Contains(q, StringComparison.OrdinalIgnoreCase))
            && (SelectedFilter switch
            {
                "Active" => t.IsActive,
                "Inactive" => !t.IsActive,
                _ => true
            }));

        LeaveTypes.Clear();
        foreach (var t in matches)
            LeaveTypes.Add(t);
    }

    [RelayCommand]
    private Task AddAsync() => Nav.GoAsync("leavetypeedit?id=0");

    [RelayCommand]
    private Task EditAsync(LeaveType type) => Nav.GoAsync($"leavetypeedit?id={type.LeaveTypeId}");
}
