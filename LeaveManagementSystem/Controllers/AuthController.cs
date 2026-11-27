using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers;

[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly PasswordResetService _passwordResetService;

    public AuthController(AuthService authService, PasswordResetService passwordResetService)
    {
        _authService = authService;
        _passwordResetService = passwordResetService;
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponseDto<LoginResponseDto>>> Login(
        LoginDto loginDto)
    {
        var response = await _authService.LoginAsync(loginDto);

        return Ok(ApiResponseDto<LoginResponseDto>.Success(
            StatusCodes.Status200OK,
            "Login successful.",
            response));
    }

    // POST: api/auth/forgot-password
    // No sign-in needed. Sends a reset request to the managers, who set a new password and share it.
    // The answer is the same whether or not the username exists, so it cannot be used to guess usernames.
    [HttpPost("forgot-password")]
    public async Task<ActionResult<ApiResponseDto<object>>> ForgotPassword(ForgotPasswordDto dto)
    {
        await _passwordResetService.RequestResetAsync(dto);

        return Ok(ApiResponseDto<object>.Success(
            StatusCodes.Status200OK,
            "If this username exists, your request has been sent to your manager.",
            null));
    }
}
