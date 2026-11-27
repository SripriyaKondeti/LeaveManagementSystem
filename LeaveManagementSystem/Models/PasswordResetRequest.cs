namespace LeaveManagementSystem.Models;

// A "forgot password" request sent from the sign-in screen.
// A manager handles it by setting a new password (Completed) or by dismissing it.
// It is Cancelled automatically when the user signs in with their old password after all.
public class PasswordResetRequest
{
    public int PasswordResetRequestId { get; set; }

    // Foreign Key
    public int UserId { get; set; }

    public string? Note { get; set; }

    // Pending, Completed, Dismissed or Cancelled
    public string Status { get; set; } = PasswordResetStatus.Pending;

    public DateTime RequestedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? ResolvedBy { get; set; }


    // Navigation Property
    public User User { get; set; } = null!;
}

public static class PasswordResetStatus
{
    public const string Pending = "Pending";
    public const string Completed = "Completed";
    public const string Dismissed = "Dismissed";
    public const string Cancelled = "Cancelled";
}
