using System.Security.Cryptography;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LmsMobile.Models;
using LmsMobile.Services;

namespace LmsMobile.ViewModels.Manager;

// The manager sets a new password for a "forgot password" request, then tells the employee what it is.
public partial class ResetPasswordViewModel : BaseViewModel, IQueryAttributable, IConfirmLeave
{
    // Same rule as the API: 8+ characters with upper and lower case, a digit and a special character.
    private static readonly Regex PasswordRule = new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,100}$");

    private readonly ApiClient _api;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(Name), nameof(Subtitle), nameof(Initial), nameof(HasNote),
        nameof(Note), nameof(RequestedText), nameof(ShareHint))]
    private PasswordResetRequest? request;

    [ObservableProperty] private string newPassword = "";
    [ObservableProperty] private string confirmPassword = "";
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HidePassword))] private bool showPassword;

    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsForm))]
    private bool isDone;

    // The password that was set, shown once so the manager can pass it on.
    [ObservableProperty] private string savedPassword = "";

    public ResetPasswordViewModel(ApiClient api) => _api = api;

    public bool IsForm => !IsDone;
    public bool HidePassword => !ShowPassword;
    public string Name => Request?.DisplayName ?? "";
    public string Subtitle => Request?.Subtitle ?? "";
    public string Initial => Request?.Initial ?? "?";
    public bool HasNote => Request?.HasNote == true;
    public string Note => Request?.QuotedNote ?? "";
    public string RequestedText => Request?.RequestedText ?? "";
    public string ShareHint => $"Let {Name} know their new password, in person or by phone.";

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("request", out var value) && value is PasswordResetRequest r)
        {
            Request = r;
        }
        query.Clear();
    }

    [RelayCommand]
    private void Generate()
    {
        NewPassword = CreatePassword();
        ConfirmPassword = NewPassword;
        ShowPassword = true; // so the manager can see what was generated
    }

    [RelayCommand]
    private Task SaveAsync() => RunAsync(async () =>
    {
        if (Request is null)
        {
            ErrorMessage = "This request could not be opened. Go back and try again.";
            return;
        }

        if (!PasswordRule.IsMatch(NewPassword))
        {
            ErrorMessage = "Use at least 8 characters with an uppercase letter, a lowercase letter, a digit and a special character.";
            return;
        }

        if (NewPassword != ConfirmPassword)
        {
            ErrorMessage = "The two passwords don't match.";
            return;
        }

        await _api.PutAsync<PasswordResetRequest>(
            $"api/password-resets/{Request.PasswordResetRequestId}/complete", new { NewPassword });

        SavedPassword = NewPassword;
        NewPassword = "";
        ConfirmPassword = "";
        IsDone = true;
        try { SemanticScreenReader.Default.Announce($"Password reset for {Name}."); }
        catch (Exception) { /* Not supported on every platform. */ }
    });

    [RelayCommand]
    private async Task CopyAsync()
    {
        await Clipboard.Default.SetTextAsync(SavedPassword);
        try { SemanticScreenReader.Default.Announce("Password copied."); }
        catch (Exception) { /* Not supported on every platform. */ }
        await Shell.Current.DisplayAlertAsync("Copied", "The new password is on the clipboard.", "OK");
    }

    [RelayCommand]
    private async Task DoneAsync()
    {
        SavedPassword = "";
        await Nav.BackAsync();
    }

    // Leaving with a half-typed password asks first; after saving, nothing is lost.
    public async Task<bool> CanLeaveAsync()
    {
        if (IsDone || (NewPassword.Length == 0 && ConfirmPassword.Length == 0)) return true;
        return await Shell.Current.DisplayAlertAsync("Discard new password?",
            $"{Name}'s password has not been changed yet.", "Discard", "Keep editing");
    }

    // 12 characters, always with every required kind, without look-alikes such as O/0 and l/1.
    private static string CreatePassword()
    {
        const string upper = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string lower = "abcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string special = "@#$%&*!?";
        const string all = upper + lower + digits + special;

        var chars = new List<char>
        {
            upper[RandomNumberGenerator.GetInt32(upper.Length)],
            lower[RandomNumberGenerator.GetInt32(lower.Length)],
            digits[RandomNumberGenerator.GetInt32(digits.Length)],
            special[RandomNumberGenerator.GetInt32(special.Length)]
        };
        while (chars.Count < 12)
            chars.Add(all[RandomNumberGenerator.GetInt32(all.Length)]);

        // Shuffle so the required kinds are not always first.
        for (var i = chars.Count - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }
        return new string(chars.ToArray());
    }
}
