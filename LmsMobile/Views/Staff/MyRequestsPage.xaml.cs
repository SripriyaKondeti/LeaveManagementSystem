using LmsMobile.ViewModels.Staff;

namespace LmsMobile.Views.Staff;

public partial class MyRequestsPage : ContentPage
{
    private readonly MyRequestsViewModel _vm;

    public MyRequestsPage(MyRequestsViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.LoadAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.ResetLinkFilter();
    }

    // Tapping the text next to the checkbox toggles it too (bigger target).
    private void OnDateRangeLabelTapped(object? sender, TappedEventArgs e) =>
        _vm.UseDateRange = !_vm.UseDateRange;
}
