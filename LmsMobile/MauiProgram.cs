 using Microsoft.Extensions.Logging;
using LmsMobile.Services;
using LmsMobile.ViewModels;
using LmsMobile.ViewModels.Manager;
using LmsMobile.ViewModels.Staff;
using LmsMobile.Views;
using LmsMobile.Views.Manager;
using LmsMobile.Views.Staff;

namespace LmsMobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<SessionService>();
		builder.Services.AddTransient<AuthHeaderHandler>();
		builder.Services.AddHttpClient<ApiClient>(c =>
			{
				c.BaseAddress = new Uri(ApiConfig.BaseUrl);
				c.Timeout = TimeSpan.FromSeconds(20);
			})
			.AddHttpMessageHandler<AuthHeaderHandler>();

		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<ForgotPasswordPage>();
		builder.Services.AddTransient<ForgotPasswordViewModel>();

		builder.Services.AddTransient<EmployeeHomePage>();
		builder.Services.AddTransient<EmployeeHomeViewModel>();
		builder.Services.AddTransient<RequestLeavePage>();
		builder.Services.AddTransient<RequestLeaveViewModel>();
		builder.Services.AddTransient<MyRequestsPage>();
		builder.Services.AddTransient<MyRequestsViewModel>();
		builder.Services.AddTransient<ProfilePage>();
		builder.Services.AddTransient<ProfileViewModel>();
		builder.Services.AddTransient<ManagerHomePage>();
		builder.Services.AddTransient<ManagerHomeViewModel>();
		builder.Services.AddTransient<TeamPage>();
		builder.Services.AddTransient<TeamViewModel>();
		builder.Services.AddTransient<EmployeeDetailPage>();
		builder.Services.AddTransient<EmployeeDetailViewModel>();
		builder.Services.AddTransient<EmployeeEditPage>();
		builder.Services.AddTransient<EmployeeEditViewModel>();
		builder.Services.AddTransient<ApprovalsPage>();
		builder.Services.AddTransient<ApprovalsViewModel>();
		builder.Services.AddTransient<LeaveRequestsPage>();
		builder.Services.AddTransient<LeaveRequestsViewModel>();
		builder.Services.AddTransient<LeaveTypesPage>();
		builder.Services.AddTransient<LeaveTypesViewModel>();
		builder.Services.AddTransient<LeaveTypeEditPage>();
		builder.Services.AddTransient<LeaveTypeEditViewModel>();
		builder.Services.AddTransient<PasswordResetsPage>();
		builder.Services.AddTransient<PasswordResetsViewModel>();
		builder.Services.AddTransient<ResetPasswordPage>();
		builder.Services.AddTransient<ResetPasswordViewModel>();

#if WINDOWS
		// The app has no toolbar overflow items, so hide WinUI's empty "More options" (…) button.
		Microsoft.Maui.Handlers.ToolbarHandler.Mapper.AppendToMapping("HideOverflow", (handler, _) =>
		{
			if (handler.PlatformView is Microsoft.UI.Xaml.FrameworkElement toolbar)
			{
				HideOverflowButton(toolbar);
				toolbar.Loaded += (_, _) => HideOverflowButton(toolbar);
			}
		});

		// Screen readers otherwise announce every list row as "ItemTemplateContext":
		// give each row the item's own description (the models' ToString()).
		Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper.AppendToMapping("RowNames", (handler, _) =>
		{
			if (handler.PlatformView is Microsoft.UI.Xaml.Controls.ListViewBase list)
			{
				list.ContainerContentChanging += (_, e) =>
				{
					var item = (e.Item as Microsoft.Maui.Controls.Platform.ItemTemplateContext)?.Item ?? e.Item;
					Microsoft.UI.Xaml.Automation.AutomationProperties.SetName(e.ItemContainer, item?.ToString() ?? "");
				};
			}
		});
#endif

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}

#if WINDOWS
	private static void HideOverflowButton(Microsoft.UI.Xaml.DependencyObject root)
	{
		// MAUI's toolbar names its command bar "commandBar".
		if (root is Microsoft.UI.Xaml.FrameworkElement fe
			&& fe.FindName("commandBar") is Microsoft.UI.Xaml.Controls.CommandBar named)
		{
			named.OverflowButtonVisibility = Microsoft.UI.Xaml.Controls.CommandBarOverflowButtonVisibility.Collapsed;
		}

		var count = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChildrenCount(root);
		for (var i = 0; i < count; i++)
		{
			var child = Microsoft.UI.Xaml.Media.VisualTreeHelper.GetChild(root, i);
			if (child is Microsoft.UI.Xaml.Controls.CommandBar bar)
				bar.OverflowButtonVisibility = Microsoft.UI.Xaml.Controls.CommandBarOverflowButtonVisibility.Collapsed;
			HideOverflowButton(child);
		}
	}
#endif
}
