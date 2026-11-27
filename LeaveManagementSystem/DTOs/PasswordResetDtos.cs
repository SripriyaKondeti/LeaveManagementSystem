using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.DTOs;

// POST api/auth/forgot-password (no sign-in needed)
public class ForgotPasswordDto
{
    [Required, StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Note { get; set; }
}

// PUT api/password-resets/{id}/complete
public class ResetPasswordDto
{
    // Same rules as the password chosen when an employee is created.
    [Required, StringLength(100, MinimumLength = 8)]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).+$",
        ErrorMessage = "Password must contain an uppercase letter, a lowercase letter, a digit and a special character.")]
    public string NewPassword { get; set; } = string.Empty;
}

public class PasswordResetRequestDto
{
    public int PasswordResetRequestId { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public int? EmployeeId { get; set; }

    public string? EmployeeName { get; set; }

    public string? EmployeeCode { get; set; }

    public string? Email { get; set; }

    public string? Note { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime RequestedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? ResolvedBy { get; set; }
}
