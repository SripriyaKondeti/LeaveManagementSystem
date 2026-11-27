using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Services;

namespace LmsMobile.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isRefreshing;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasError))]
    private string? errorMessage;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    // Screen readers read errors out loud as soon as they appear.
    partial void OnErrorMessageChanged(string? value)
    {
        if (string.IsNullOrEmpty(value)) return;
        try { SemanticScreenReader.Default.Announce(value); }
        catch (Exception) { /* Not supported on every platform. */ }
    }

    // Override to fetch the data a screen needs.
    protected virtual Task LoadCoreAsync() => Task.CompletedTask;

    public Task LoadAsync() => RunAsync(LoadCoreAsync);

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        try
        {
            await RunAsync(LoadCoreAsync);
        }
        finally
        {
            IsRefreshing = false;
        }
    }

    protected async Task RunAsync(Func<Task> action)
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            await action();
        }
        catch (ApiException ex)
        {
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            // Log the real cause so a generic message can still be diagnosed (Output window in Visual Studio).
            System.Diagnostics.Debug.WriteLine($"[{GetType().Name}] {ex}");
            ErrorMessage = "Something went wrong. Please try again.";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
