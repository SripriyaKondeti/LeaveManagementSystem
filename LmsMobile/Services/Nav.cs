namespace LmsMobile.Services;

// Single entry point for page navigation.
// Ignores extra taps while a navigation is still running, so a double tap never opens a page twice.
public static class Nav
{
    private static bool _navigating;

    public static Task GoAsync(string route) => GoAsync(route, null);

    // Passes objects to the next page (received in its IQueryAttributable.ApplyQueryAttributes).
    public static async Task GoAsync(string route, IDictionary<string, object>? parameters)
    {
        if (_navigating) return;
        _navigating = true;
        try
        {
            if (parameters is null)
                await Shell.Current.GoToAsync(route);
            else
                await Shell.Current.GoToAsync(route, parameters);
        }
        finally
        {
            _navigating = false;
        }
    }

    // Back asks the current page first, so unsaved edits are never lost silently.
    public static async Task BackAsync()
    {
        if (Shell.Current.CurrentPage?.BindingContext is IConfirmLeave page && !await page.CanLeaveAsync())
            return;
        await GoAsync("..");
    }
}

// Implemented by view models that hold unsaved edits.
public interface IConfirmLeave
{
    Task<bool> CanLeaveAsync();
}
