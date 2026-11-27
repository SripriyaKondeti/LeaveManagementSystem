using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LeaveManagementSystem.Controllers;

// Managers handle "forgot password" requests sent from the sign-in screen.
// (The request itself is sent to POST api/auth/forgot-password, which needs no sign-in.)
[Route("api/password-resets")]
[ApiController]
[Authorize(Roles = "Manager")]
public class PasswordResetController : ControllerBase
{
    private readonly PasswordResetService _passwordResetService;

    public PasswordResetController(PasswordResetService passwordResetService)
    {
        _passwordResetService = passwordResetService;
    }

    // GET: api/password-resets?status=Pending
    [HttpGet]
    public async Task<ActionResult<ApiResponseDto<IEnumerable<PasswordResetRequestDto>>>> GetRequests(string? status)
    {
        var requests = await _passwordResetService.GetRequestsAsync(status);

        var message = requests.Any()
            ? "Password reset requests retrieved successfully."
            : "No password reset requests found.";

        return Ok(ApiResponseDto<IEnumerable<PasswordResetRequestDto>>.Success(200, message, requests));
    }

    // PUT: api/password-resets/{id}/complete
    // Sets the new password. The manager then shares it with the employee.
    [HttpPut("{id}/complete")]
    public async Task<ActionResult<ApiResponseDto<PasswordResetRequestDto>>> Complete(int id, ResetPasswordDto dto)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponseDto<object>.Failure(400, "Password reset request ID must be greater than zero."));
        }

        var result = await _passwordResetService.CompleteAsync(id, dto.NewPassword, User.FindFirstValue(ClaimTypes.Name));

        return Ok(ApiResponseDto<PasswordResetRequestDto>.Success(200, "Password reset successfully.", result));
    }

    // PUT: api/password-resets/{id}/dismiss
    [HttpPut("{id}/dismiss")]
    public async Task<ActionResult<ApiResponseDto<PasswordResetRequestDto>>> Dismiss(int id)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponseDto<object>.Failure(400, "Password reset request ID must be greater than zero."));
        }

        var result = await _passwordResetService.DismissAsync(id, User.FindFirstValue(ClaimTypes.Name));

        return Ok(ApiResponseDto<PasswordResetRequestDto>.Success(200, "Password reset request dismissed.", result));
    }
}
