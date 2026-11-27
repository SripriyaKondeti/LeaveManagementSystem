using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Staff;

public partial class ProfileViewModel : BaseViewModel, IConfirmLeave
{
    private readonly ApiClient _api;
    private readonly SessionService _session;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasChanges)), NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private Employee? profile;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasChanges)), NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string name = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasChanges)), NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string email = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasChanges)), NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string department = "";

    // Which field is open for editing (its pencil was tapped). Read-only fields never open.
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsEditing))] private bool isEditingName;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsEditing))] private bool isEditingEmail;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsEditing))] private bool isEditingDepartment;

    public bool IsEditing => IsEditingName || IsEditingEmail || IsEditingDepartment;

    // True when the form differs from what is saved on the server.
    public bool HasChanges => Profile is not null
        && (Name.Trim() != Profile.Name || Email.Trim() != Profile.Email || Department.Trim() != Profile.Department);

    public ProfileViewModel(ApiClient api, SessionService session)
    {
        _api = api;
        _session = session;
    }

    protected override async Task LoadCoreAsync()
    {
        var id = _session.EmployeeId
            ?? throw new ApiException(0, "Your account is not linked to an employee record.");

        // Coming back to the page must not wipe edits the user has not saved yet.
        if (HasChanges) return;

        var me = await _api.GetAsync<Employee>($"api/employees/{id}");
        Apply(me);
    }

    [RelayCommand(CanExecute = nameof(HasChanges))]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (Profile is null) return;

        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Department))
        {
            ErrorMessage = "Name, email and department are required.";
            return;
        }

        if (!Email.Contains('@'))
        {
            ErrorMessage = "Enter a valid email address.";
            return;
        }

        if (!HasChanges)
        {
            ErrorMessage = "There are no changes to save.";
            return;
        }

        var ok = await Shell.Current.DisplayAlertAsync("Save changes",
            "Do you want to save the changes to your profile?", "Save", "Cancel");
        if (!ok) return;

        // Code, joining date and status are sent back unchanged (employees cannot change IsActive).
        var update = new Employee
        {
            EmployeeId = Profile.EmployeeId,
            EmployeeCode = Profile.EmployeeCode,
            JoiningDate = Profile.JoiningDate,
            IsActive = Profile.IsActive,
            Name = Name.Trim(),
            Email = Email.Trim(),
            Department = Department.Trim()
        };

        var saved = await _api.PutAsync<Employee>($"api/employees/{update.EmployeeId}", update);
        Apply(saved);
        await Shell.Current.DisplayAlertAsync("Saved", "Your details were updated.", "OK");
    });

    public async Task<bool> CanLeaveAsync()
    {
        if (!HasChanges) return true;
        var discard = await Shell.Current.DisplayAlertAsync("Unsaved changes",
            "You have changes that are not saved. Leave and discard them?", "Discard", "Stay");
        if (discard) Discard();
        return discard;
    }

    // Pencil tapped: open that one field for editing.
    [RelayCommand]
    private void EditField(string field)
    {
        ErrorMessage = null;
        switch (field)
        {
            case nameof(Name): IsEditingName = true; break;
            case nameof(Email): IsEditingEmail = true; break;
            case nameof(Department): IsEditingDepartment = true; break;
        }
    }

    // "Discard changes": puts the form back to the last saved values and closes any open field.
    [RelayCommand]
    private void Discard()
    {
        if (Profile is null) return;
        ErrorMessage = null;
        Apply(Profile);
    }

    private void Apply(Employee e)
    {
        IsEditingName = IsEditingEmail = IsEditingDepartment = false;
        Profile = e;
        Name = e.Name;
        Email = e.Email;
        Department = e.Department;
    }
}
