using LmsMobile.Services;

namespace LmsMobile.Controls;

public partial class PageHeader : ContentView
{
    private const string ProfileOption = "My Profile";
    private const string SignOutOption = "Sign Out";

    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(PageHeader), "",
        propertyChanged: (b, _, v) => ((PageHeader)b).TitleLabel.Text = (string?)v ?? "");

    // Set on sub-pages: shows "← <BackText>" so users always know where Back goes.
    public static readonly BindableProperty BackTextProperty = BindableProperty.Create(
        nameof(BackText), typeof(string), typeof(PageHeader), null,
        propertyChanged: (b, _, v) => ((PageHeader)b).UpdateBack((string?)v));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string? BackText
    {
        get => (string?)GetValue(BackTextProperty);
        set => SetValue(BackTextProperty, value);
    }

    private static SessionService Session =>
        IPlatformApplication.Current!.Services.GetRequiredService<SessionService>();

    public PageHeader()
    {
        InitializeComponent();
        AvatarLabel.Text = Session.Initial;
        SemanticProperties.SetDescription(Avatar, $"Account menu for {Session.DisplayName ?? "you"}");
    }

    private void UpdateBack(string? text)
    {
        BackButton.IsVisible = !string.IsNullOrWhiteSpace(text);
        BackButton.Text = $"← {text}";
        SemanticProperties.SetDescription(BackButton, text == "Back" ? "Go back" : $"Back to {text}");
    }

    private async void OnBackClicked(object? sender, EventArgs e) => await Nav.BackAsync();

    private async void OnAvatarTapped(object? sender, TappedEventArgs e)
    {
#if WINDOWS
        // Desktop: a real drop-down menu anchored under the avatar.
        if (ShowWindowsMenu()) return;
#endif
        // Phones: the platform's native action sheet.
        var session = Session;
        var options = session.IsManager
            ? new[] { SignOutOption }
            : new[] { ProfileOption, SignOutOption };

        var choice = await Shell.Current.DisplayActionSheetAsync(
            $"{session.DisplayName ?? "Account"} · {session.Role}", "Cancel", null, options);

        if (choice == ProfileOption)
            await Nav.GoAsync("profile");
        else if (choice == SignOutOption)
            await SignOutAsync();
    }

#if WINDOWS
    private bool ShowWindowsMenu()
    {
        if (Avatar.Handler?.PlatformView is not Microsoft.UI.Xaml.FrameworkElement anchor) return false;

        var session = Session;
        var menu = new Microsoft.UI.Xaml.Controls.MenuFlyout
        {
            Placement = Microsoft.UI.Xaml.Controls.Primitives.FlyoutPlacementMode.BottomEdgeAlignedRight
        };

        // Who is signed in (information only).
        menu.Items.Add(new Microsoft.UI.Xaml.Controls.MenuFlyoutItem
        {
            Text = $"{session.DisplayName ?? "Signed in"}  ·  {session.Role}",
            IsEnabled = false
        });
        menu.Items.Add(new Microsoft.UI.Xaml.Controls.MenuFlyoutSeparator());

        if (!session.IsManager)
        {
            var profile = new Microsoft.UI.Xaml.Controls.MenuFlyoutItem
            {
                Text = ProfileOption,
                Icon = new Microsoft.UI.Xaml.Controls.SymbolIcon(Microsoft.UI.Xaml.Controls.Symbol.Contact)
            };
            profile.Click += async (_, _) => await Nav.GoAsync("profile");
            menu.Items.Add(profile);
        }

        var signOut = new Microsoft.UI.Xaml.Controls.MenuFlyoutItem
        {
            Text = SignOutOption,
            Icon = new Microsoft.UI.Xaml.Controls.FontIcon { Glyph = "" } // "Leave" (sign-out) glyph
        };
        signOut.Click += async (_, _) => await SignOutAsync();
        menu.Items.Add(signOut);

        menu.ShowAt(anchor);
        return true;
    }
#endif

    private async Task SignOutAsync()
    {
        if (!await ConfirmSignOutAsync()) return;

        Session.Clear();
        await AppShell.SignOutAsync();
    }

    private async Task<bool> ConfirmSignOutAsync()
    {
        const string title = "Sign out?";
        const string message = "You will need to sign in again to use the app.";
#if WINDOWS
        // Native dialog with "Sign Out" as the highlighted default button (Enter), Cancel on Esc.
        if (Avatar.Handler?.PlatformView is Microsoft.UI.Xaml.FrameworkElement { XamlRoot: { } root })
        {
            var dialog = new Microsoft.UI.Xaml.Controls.ContentDialog
            {
                XamlRoot = root,
                Title = title,
                Content = message,
                PrimaryButtonText = "Sign Out",
                CloseButtonText = "Cancel",
                DefaultButton = Microsoft.UI.Xaml.Controls.ContentDialogButton.Primary
            };
            // Brand purple for the highlighted button instead of the Windows accent colour (white text stays AA).
            static Microsoft.UI.Xaml.Media.SolidColorBrush Brush(byte r, byte g, byte b) =>
                new(Windows.UI.Color.FromArgb(255, r, g, b));
            dialog.Resources["AccentButtonBackground"] = Brush(0x51, 0x2B, 0xD4);
            dialog.Resources["AccentButtonBackgroundPointerOver"] = Brush(0x63, 0x3F, 0xE0);
            dialog.Resources["AccentButtonBackgroundPressed"] = Brush(0x41, 0x1F, 0xB5);
            return await dialog.ShowAsync() == Microsoft.UI.Xaml.Controls.ContentDialogResult.Primary;
        }
#endif
        return await Shell.Current.DisplayAlertAsync(title, message, "Sign Out", "Cancel");
    }
}
