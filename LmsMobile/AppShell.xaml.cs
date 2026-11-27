using LmsMobile.Services;
using LmsMobile.Views.Manager;
using LmsMobile.Views.Staff;

namespace LmsMobile;

public partial class AppShell : Shell
{
    private const string EmployeeBarRoute = "employee";
    private const string ManagerBarRoute = "manager";

    public AppShell()
    {
        InitializeComponent();

        // Pages opened from a tab.
        Routing.RegisterRoute("employeedetail", typeof(EmployeeDetailPage));
        Routing.RegisterRoute("employeeedit", typeof(EmployeeEditPage));
        Routing.RegisterRoute("leavetypeedit", typeof(LeaveTypeEditPage));
        Routing.RegisterRoute("leaverequests", typeof(LeaveRequestsPage));
        Routing.RegisterRoute("profile", typeof(ProfilePage)); // opened from the profile icon, not a tab
        Routing.RegisterRoute("passwordresets", typeof(PasswordResetsPage));
        Routing.RegisterRoute("resetpassword", typeof(ResetPasswordPage));
        Routing.RegisterRoute("forgotpassword", typeof(Views.ForgotPasswordPage)); // opened from Sign In
    }

    // Only the tabs of the signed-in role are ever created.
    public static async Task GoHomeAsync(SessionService session)
    {
        var shell = (AppShell)Current;
        shell.RemoveRoleTabs();
        shell.Items.Add(session.IsManager ? BuildManagerTabs() : BuildEmployeeTabs());
        await shell.GoToAsync(session.IsManager ? $"//{ManagerBarRoute}" : $"//{EmployeeBarRoute}");
    }

    public static async Task SignOutAsync()
    {
        var shell = (AppShell)Current;
        await shell.GoToAsync("//login");
        shell.RemoveRoleTabs();
    }

    public static async Task SessionExpiredAsync()
    {
        await SignOutAsync();
        await Current.DisplayAlertAsync("Session expired", "Please sign in again.", "OK");
    }

    private void RemoveRoleTabs()
    {
        foreach (var bar in Items.OfType<TabBar>().ToList())
            Items.Remove(bar);
    }

    private static TabBar BuildEmployeeTabs() => new()
    {
        Route = EmployeeBarRoute,
        Items =
        {
            Tab<EmployeeHomePage>("Home", "employeehome", "tab_home.png"),
            Tab<RequestLeavePage>("Apply Leave", "requestleave", "tab_apply.png"),
            Tab<MyRequestsPage>("My Requests", "myrequests", "tab_requests.png")
        }
    };

    private static TabBar BuildManagerTabs() => new()
    {
        Route = ManagerBarRoute,
        Items =
        {
            Tab<ManagerHomePage>("Home", "managerhome", "tab_home.png"),
            Tab<TeamPage>("Employee Data", "team", "tab_team.png"),
            Tab<ApprovalsPage>("Leave Requests", "approvals", "tab_approvals.png"),
            Tab<LeaveTypesPage>("Leave Types", "leavetypes", "tab_leavetypes.png")
        }
    };

    private static ShellContent Tab<TPage>(string title, string route, string icon) where TPage : Page => new()
    {
        Title = title,
        Route = route,
        Icon = icon,
        ContentTemplate = new DataTemplate(typeof(TPage))
    };
}
