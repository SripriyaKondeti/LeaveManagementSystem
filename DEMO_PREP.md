# LMS Mobile: Demo Prep Brief

Audience for the demo: a mobile app developer. Goal: show the app working, then explain how it is built.

## 1. The 60-second pitch (memorise this)

"LMS is a leave management system. Employees request leave and see balances. Managers approve or reject it and manage the team and leave types.
There are two parts: an **ASP.NET Core Web API** (.NET 8, SQL Server, JWT) that owns all data and business rules, and a **.NET MAUI** app (.NET 10) that is a thin client for both roles.
One C# codebase targets Android, iOS, Windows and Mac. The app is built with **MVVM** and uses no business logic of its own, only display and a few instant-feedback checks."

## 2. Vocabulary you must know (mobile dev will use these)

| Term | One-liner |
|---|---|
| **.NET MAUI** | Microsoft's cross-platform UI framework. One project, many OS targets. |
| **XAML** | XML for describing screens (like HTML). |
| **MVVM** | View (XAML) <-> ViewModel (data + commands) <-> Model (API data). The view holds no logic. |
| **Data binding** | `Text="{Binding Username}"` keeps UI and ViewModel in sync. |
| **Command** | The method a button runs (`SignInCommand`). |
| **Shell** | MAUI's navigation system: tabs, routes (`//approvals`), back stack. |
| **DI** | Dependency injection, registered in `MauiProgram.cs`. Same idea as ASP.NET. |
| **CommunityToolkit.Mvvm** | Source generators: `[ObservableProperty]` makes a notifying property, `[RelayCommand]` makes a command. |
| **SecureStorage** | OS-protected storage (Android Keystore) used to keep the JWT. |
| **Emulator** | Virtual phone on the PC. Reaches the PC as `10.0.2.2`. |
| **Hot Reload** | Edit XAML while the app runs and see it update. |

## 3. Architecture in one picture

```
Phone/Windows app (MAUI)  --HTTP+JSON, JWT-->  Web API (.NET 8)  -->  SQL Server
 Views -> ViewModels -> ApiClient               Controllers -> Services -> EF Core
```

Mobile project layout (`LmsMobile/`):

| Folder/file | Role |
|---|---|
| `MauiProgram.cs` | Startup + DI (like `Program.cs`) |
| `AppShell.xaml.cs` | Navigation. Tabs are **built in code after login**, so each role gets only its own tabs |
| `Views/` | 13 XAML screens (Login, 4 Staff, 8 Manager) |
| `ViewModels/` | One ViewModel per screen, all inherit `BaseViewModel` |
| `Services/ApiClient.cs` | The only class that touches the network |
| `Services/SessionService.cs` | Holds the JWT, role, employee id; saves to SecureStorage |
| `Models/ApiModels.cs` | C# classes matching the API JSON |
| `Resources/Styles/` | Colours and styles (`Card`, `Tag`, `ErrorText`) |
| `Platforms/` | Per-OS native files (rarely touched) |

Rule: **every screen = one View + one ViewModel with the same name.**

## 4. The five code points worth showing (and what to say)

1. **[MauiProgram.cs](LmsMobile/MauiProgram.cs)**: "Everything is registered here. A typed `HttpClient` with a 20 s timeout and an `AuthHeaderHandler` that adds the Bearer token to every call."
2. **[ApiClient.cs](LmsMobile/Services/ApiClient.cs)**: "One wrapper for GET/POST/PUT/DELETE. It unwraps the `{statusCode, message, data, errors}` envelope, converts failures into one `ApiException`, and on the first 401 sends the user to sign-in once, even if several calls fail in parallel."
3. **[BaseViewModel.cs](LmsMobile/ViewModels/BaseViewModel.cs)**: "`RunAsync` wraps every action: sets the spinner, clears old errors, catches errors and ignores double taps. Pull-to-refresh comes free."
4. **[ApprovalsViewModel.cs](LmsMobile/ViewModels/Manager/ApprovalsViewModel.cs) + [ApprovalsPage.xaml](LmsMobile/Views/Manager/ApprovalsPage.xaml)**: best MVVM example. Three API calls run in parallel with `Task.WhenAll`, are joined in memory (the API returns IDs only), and the XAML binds to a `RefreshView` + `CollectionView` with an `EmptyView`.
5. **[AppShell.xaml.cs](LmsMobile/AppShell.xaml.cs)**: "Role-based navigation: `GoHomeAsync` builds the Manager or Employee tab bar from the token's role."

## 5. Demo script (about 10 minutes)

Pre-flight (do this 30 minutes before, not live):
- Start SQL Server. Terminal 1: `cd LeaveManagementSystem; dotnet run --launch-profile http`. Open `http://localhost:5245/swagger` to confirm it is up.
- Terminal 2: `cd LmsMobile; dotnet run -f net10.0-windows10.0.19041.0` (Windows window, no emulator needed).
- For a clean story, reset the DB (see RUN_AND_MOBILE_GUIDE section 5.1) so balances match this script.
- Need both .NET 8 and .NET 10 SDKs, plus the MAUI workload.
- Path contains spaces/OneDrive: if build errors appear, copy the repo to `C:\dev\LMS_Mobile`.

Live flow:

| Step | Do | Say |
|---|---|---|
| 1 | Sign in `priya` / `Priya@123` | "Token saved in SecureStorage; next launch skips login." |
| 2 | Home: 3 balance cards | "Three API calls in parallel." |
| 3 | Request Leave: Annual, tomorrow to day after, reason, Submit | "Live day counter. Business rules live in the API." |
| 4 | Submit same dates again | Overlap error shown. "The server's message is displayed as is." |
| 5 | Profile -> Sign Out | Back to login. |
| 6 | Sign in `sai` / `Sai@123` | "Different role, different tabs." |
| 7 | Home -> Pending tile -> Approvals -> Approve with a comment | Walk through the Approvals code (point 4 above). |
| 8 | Team -> search "pri" -> Priya | Balance now 13 of 15 and history shows Approved. |
| 9 | Team -> Add employee (code `EMP005`, username, password) | "Creates login and balances in one call." |
| 10 | Leave Types -> Add "Study Leave" | "Every active employee gets a balance." |

Optional close: sign in as `priya` again and show the request is now green/Approved. Then show Swagger.

Demo logins: `sai`/`Sai@123` (Manager); `priya`/`Priya@123`, `poojitha`/`Poojitha@123`, `arjun`/`Arjun@123` (Employees).

## 6. Questions a mobile developer will likely ask (with honest answers)

| Question | Answer |
|---|---|
| Why MAUI and not Flutter/React Native? | The team and backend are .NET, so we share skills and C# models, and get one codebase for 4 platforms. |
| Why MVVM? | Separates UI from logic, makes ViewModels testable, and is the standard MAUI pattern. |
| Where is state/auth kept? | `SessionService` singleton, JWT in SecureStorage, expiry read from the token. |
| How is offline handled? | It is not. Online only; the app shows "Cannot reach the server" errors. |
| Any mobile tests? | No. Only 8 backend unit tests. Say it plainly. |
| Does it run on iOS? | Targets exist but need a Mac and are unverified. Windows verified; Android per the guide. |
| Refresh tokens? | None. Token lasts 2 hours, then the user signs in again. |
| Why are tabs built in code? | So an employee never even has manager tabs. The API also enforces roles (403). |
| Compiled bindings? | Yes, `x:DataType` on pages, so binding typos fail at build time. XAML source generation is on. |
| How do you add a screen? | 6 steps: model, ViewModel, XAML, code-behind, DI registration, tab or route. See RUN_AND_MOBILE_GUIDE section 18. |

## 7. Known weaknesses: say them first, before they find them

- JWT signing key is committed in `appsettings.json` (move to user-secrets).
- Android allows cleartext HTTP and the base URL is hard-coded in [ApiConfig.cs](LmsMobile/Services/ApiConfig.cs). Production needs HTTPS and a configurable URL.
- App identity is still the template one (`com.companyname.lmsmobile`, title "LmsMobile").
- No refresh tokens; no offline mode; no mobile tests.
- Pending requests do not reserve balance, so two pending requests can exceed the balance and the second approval then fails.
- The manager account has no employee record, so managers cannot request leave.
- Seeded Casual Leave balance (12) differs from its max (5). Employee Saritha has no login.

## 8. If something breaks live

| Symptom | Fix |
|---|---|
| "Cannot reach the server" | API is not running, or wrong address. Check `/swagger` in a browser. |
| "Invalid username or password" | Check the casing (`Sai@123`). Reset the DB if it was created before the seeder ran. |
| "Session expired" popup | Token lasted 2 hours; sign in again. |
| Build errors | Delete `bin` and `obj` in `LmsMobile`, rebuild. Or move to a short path. |
| Total failure | Fall back to Swagger (`/swagger`) and walk through the code instead. |

## 9. Where to read more

- [APPLICATION_GUIDE.md](APPLICATION_GUIDE.md): what the project is, roles, business rules, API reference.
- [RUN_AND_MOBILE_GUIDE.md](RUN_AND_MOBILE_GUIDE.md): setup, screens, MVVM walkthrough, add-a-screen tutorial.
