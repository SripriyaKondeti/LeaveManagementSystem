using LmsMobile.ViewModels.Manager;

namespace LmsMobile.Views.Manager;

public partial class LeaveRequestsPage : ContentPage
{
    private readonly LeaveRequestsViewModel _vm;

    public LeaveRequestsPage(LeaveRequestsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }
}
