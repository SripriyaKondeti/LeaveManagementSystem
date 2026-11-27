using System.Text.Json.Serialization;

namespace LmsMobile.Models;

public class ApiResponse<T>
{
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
}

public class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class LoginResponse
{
    public string Token { get; set; } = "";
    public string Role { get; set; } = "";
}

public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeCode { get; set; } = "";
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Department { get; set; } = "";
    public DateTime JoiningDate { get; set; }
    public bool IsActive { get; set; }

    [JsonIgnore] public bool IsInactive => !IsActive;
    [JsonIgnore] public string Subtitle => $"{EmployeeCode} · {Department}";
    [JsonIgnore] public string StatusText => IsActive ? "Active" : "Inactive";
    [JsonIgnore] public string Initial => string.IsNullOrWhiteSpace(Name) ? "?" : Name.Trim()[..1].ToUpperInvariant();
    [JsonIgnore] public string JoiningText => JoiningDate == default ? "—" : JoiningDate.ToString("dd MMM yyyy");
    [JsonIgnore] public bool IsAlternate { get; set; } // zebra striping in the table

    // Read out by screen readers for a list row.
    public override string ToString() => $"{Name}, {EmployeeCode}, {Department}, {StatusText}";
}

public class CreateEmployeeRequest : Employee
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "Employee";
}

public class LeaveType
{
    public int LeaveTypeId { get; set; }
    public string LeaveTypeName { get; set; } = "";
    public int MaximumDays { get; set; }
    public bool IsActive { get; set; }

    [JsonIgnore] public string Summary => $"Max {MaximumDays} days";
    [JsonIgnore] public string StatusText => IsActive ? "Active" : "Inactive";

    public override string ToString() => $"{LeaveTypeName}, maximum {MaximumDays} days, {StatusText}";
}

public class LeaveBalance
{
    public string LeaveType { get; set; } = "";
    public int TotalDays { get; set; }
    public int UsedDays { get; set; }
    public int RemainingDays { get; set; }

    [JsonIgnore] public string OfTotal => $"of {TotalDays} days";
    [JsonIgnore] public string SpokenText => $"{LeaveType}: {RemainingDays} days left out of {TotalDays}";
    [JsonIgnore] public string Detail =>$"{RemainingDays} left / {TotalDays} total · {UsedDays} used";
}

public class LeaveRequest
{
    public int LeaveRequestId { get; set; }
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Reason { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime AppliedDate { get; set; }
    public string? ApprovedBy { get; set; }
    public string? Comments { get; set; }

    [JsonIgnore] public string LeaveTypeName { get; set; } = "";
    [JsonIgnore] public string EmployeeName { get; set; } = "";
    [JsonIgnore] public int Days => (ToDate.Date - FromDate.Date).Days + 1;
    [JsonIgnore] public string DateRange => $"{FromDate:dd MMM} – {ToDate:dd MMM yyyy} ({Days} {(Days == 1 ? "day" : "days")})";
    [JsonIgnore] public bool HasComments => !string.IsNullOrWhiteSpace(Comments);
    // Only the employee's own pending requests can be withdrawn (the API enforces this too).
    [JsonIgnore] public bool CanWithdraw => string.Equals(Status, "Pending", StringComparison.OrdinalIgnoreCase);
    [JsonIgnore] public string CommentText => $"Manager: {Comments}";
    // Table cells (My Requests).
    [JsonIgnore] public string FromText => FromDate.ToString("dd MMM yyyy");
    [JsonIgnore] public string ToText => ToDate.ToString("dd MMM yyyy");
    [JsonIgnore] public string AppliedText => AppliedDate.ToString("dd MMM yyyy");
    [JsonIgnore] public string CommentsOrDash => string.IsNullOrWhiteSpace(Comments) ? "—" : Comments!;
    [JsonIgnore] public bool IsAlternate { get; set; } // zebra striping

    [JsonIgnore] public bool HasDecider =>!string.IsNullOrWhiteSpace(ApprovedBy);
    [JsonIgnore] public string DecidedText => $"{Status} by {ApprovedBy}";

    public override string ToString() =>
        $"{(EmployeeName.Length > 0 ? EmployeeName + ", " : "")}{LeaveTypeName}, {DateRange}, {Status}";

    // Search used by the request lists: a plain number matches the leave duration in days,
    // any other text matches employee name, leave type, date range (e.g. "Dec", "3 days"), reason or status.
    public bool Matches(string? query)
    {
        var q = query?.Trim() ?? "";
        if (q.Length == 0) return true;
        if (int.TryParse(q, out var days)) return Days == days;

        return EmployeeName.Contains(q, StringComparison.OrdinalIgnoreCase)
            || LeaveTypeName.Contains(q, StringComparison.OrdinalIgnoreCase)
            || DateRange.Contains(q, StringComparison.OrdinalIgnoreCase)
            || Reason.Contains(q, StringComparison.OrdinalIgnoreCase)
            || Status.Contains(q, StringComparison.OrdinalIgnoreCase);
    }
}

public class CreateLeaveRequest
{
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string Reason { get; set; } = "";
}

public class LeaveAction
{
    public string? Comments { get; set; }
}

public class LeaveSummary
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int PendingRequests { get; set; }
    public int ApprovedRequests { get; set; }
    public int RejectedRequests { get; set; }
    public int TotalLeavesTaken { get; set; }
}

// A "forgot password" request, as the manager sees it.
public class PasswordResetRequest
{
    public int PasswordResetRequestId { get; set; }
    public string Username { get; set; } = "";
    public string Role { get; set; } = "";
    public int? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public string? EmployeeCode { get; set; }
    public string? Email { get; set; }
    public string? Note { get; set; }
    public string Status { get; set; } = "";
    public DateTime RequestedAt { get; set; }

    [JsonIgnore] public string DisplayName => string.IsNullOrWhiteSpace(EmployeeName) ? Username : EmployeeName!;
    [JsonIgnore] public string Initial => DisplayName.Length == 0 ? "?" : DisplayName[..1].ToUpperInvariant();
    [JsonIgnore] public string Subtitle => string.Join(" · ",
        new[] { EmployeeCode, $"Username: {Username}", Role }.Where(s => !string.IsNullOrWhiteSpace(s)));
    [JsonIgnore] public string RequestedText => $"Requested {RequestedAt.ToLocalTime():dd MMM yyyy, h:mm tt}";
    [JsonIgnore] public bool HasNote => !string.IsNullOrWhiteSpace(Note);
    [JsonIgnore] public bool HasEmail => !string.IsNullOrWhiteSpace(Email);
    [JsonIgnore] public string QuotedNote => $"“{Note}”";

    public override string ToString() =>
        $"{DisplayName}, {RequestedText}{(HasNote ? $", note: {Note}" : "")}";
}
