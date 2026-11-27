using System.ComponentModel;
using LmsMobile.ViewModels.Staff;

namespace LmsMobile.Views.Staff;

public partial class ProfilePage : ContentPage
{
    private readonly ProfileViewModel _vm;

    public ProfilePage(ProfileViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        _vm.PropertyChanged += OnViewModelChanged;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }

    // When a pencil opens a field, put the cursor in it so the user can type straight away.
    private void OnViewModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        Entry? entry = e.PropertyName switch
        {
            nameof(ProfileViewModel.IsEditingName) when _vm.IsEditingName => NameEntry,
            nameof(ProfileViewModel.IsEditingEmail) when _vm.IsEditingEmail => EmailEntry,
            nameof(ProfileViewModel.IsEditingDepartment) when _vm.IsEditingDepartment => DepartmentEntry,
            _ => null
        };
        if (entry is not null)
            Dispatcher.Dispatch(() => entry.Focus());
    }
}
