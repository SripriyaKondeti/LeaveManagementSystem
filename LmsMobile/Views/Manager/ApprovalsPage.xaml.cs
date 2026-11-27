using LmsMobile.ViewModels.Manager;

namespace LmsMobile.Views.Manager;

public partial class ApprovalsPage : ContentPage
{
    private readonly ApprovalsViewModel _vm;

    public ApprovalsPage(ApprovalsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }

    // Tapping the text next to the checkbox toggles it too (bigger target).
    private void OnDateRangeLabelTapped(object? sender, TappedEventArgs e) =>
        _vm.UseDateRange = !_vm.UseDateRange;
}
