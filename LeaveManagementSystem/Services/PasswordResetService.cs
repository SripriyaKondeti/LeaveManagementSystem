using LeaveManagementSystem.Data;
using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Middleware;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Services;

public class PasswordResetService
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public PasswordResetService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Records a request for the manager. Unknown usernames are ignored on purpose:
    // the caller always gets the same answer, so the endpoint cannot be used to find valid usernames.
    // A user has at most one pending request; asking again just refreshes it.
    public async Task RequestResetAsync(ForgotPasswordDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username))
        {
            throw new InvalidOperationException("Username cannot be empty.");
        }

        var username = dto.Username.Trim();
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == username);

        if (user == null)
        {
            return;
        }

        var note = string.IsNullOrWhiteSpace(dto.Note) ? null : dto.Note.Trim();

        var pending = await _context.PasswordResetRequests.FirstOrDefaultAsync(r =>
            r.UserId == user.UserId && r.Status == PasswordResetStatus.Pending);

        if (pending != null)
        {
            pending.RequestedAt = DateTime.UtcNow;
            pending.Note = note ?? pending.Note;
        }
        else
        {
            _context.PasswordResetRequests.Add(new PasswordResetRequest
            {
                UserId = user.UserId,
                Note = note,
                Status = PasswordResetStatus.Pending,
                RequestedAt = DateTime.UtcNow
            });
        }

        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<PasswordResetRequestDto>> GetRequestsAsync(string? status)
    {
        var query = _context.PasswordResetRequests
            .Include(r => r.User)
            .ThenInclude(u => u.Employee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(r => r.Status == status.Trim());
        }

        var requests = await query
            .OrderByDescending(r => r.RequestedAt)
            .ToListAsync();

        return requests.Select(MapToDto);
    }

    // Sets the new password chosen by the manager and closes the request.
    public async Task<PasswordResetRequestDto> CompleteAsync(int id, string newPassword, string? managerName)
    {
        var request = await GetPendingAsync(id);

        request.User.PasswordHash = _passwordHasher.HashPassword(request.User, newPassword);
        Resolve(request, PasswordResetStatus.Completed, managerName);

        await _context.SaveChangesAsync();

        return MapToDto(request);
    }

    // Closes the request without changing the password (e.g. the manager did not recognise it).
    public async Task<PasswordResetRequestDto> DismissAsync(int id, string? managerName)
    {
        var request = await GetPendingAsync(id);

        Resolve(request, PasswordResetStatus.Dismissed, managerName);

        await _context.SaveChangesAsync();

        return MapToDto(request);
    }

    // Called after a successful sign-in: the user remembered their password, so nothing is left to do.
    public async Task CancelPendingForUserAsync(int userId)
    {
        var pending = await _context.PasswordResetRequests
            .Where(r => r.UserId == userId && r.Status == PasswordResetStatus.Pending)
            .ToListAsync();

        if (pending.Count == 0)
        {
            return;
        }

        foreach (var request in pending)
        {
            Resolve(request, PasswordResetStatus.Cancelled, null);
        }

        await _context.SaveChangesAsync();
    }

    private async Task<PasswordResetRequest> GetPendingAsync(int id)
    {
        if (id <= 0)
        {
            throw new InvalidOperationException("Password reset request ID must be greater than zero.");
        }

        var request = await _context.PasswordResetRequests
            .Include(r => r.User)
            .ThenInclude(u => u.Employee)
            .FirstOrDefaultAsync(r => r.PasswordResetRequestId == id)
            ?? throw new KeyNotFoundException($"Password reset request with ID {id} does not exist.");

        if (request.Status != PasswordResetStatus.Pending)
        {
            throw new ConflictException(
                $"This password reset request is already {request.Status.ToLowerInvariant()}.");
        }

        return request;
    }

    private static void Resolve(PasswordResetRequest request, string status, string? managerName)
    {
        request.Status = status;
        request.ResolvedAt = DateTime.UtcNow;
        request.ResolvedBy = managerName;
    }

    private static PasswordResetRequestDto MapToDto(PasswordResetRequest r) => new()
    {
        PasswordResetRequestId = r.PasswordResetRequestId,
        Username = r.User.Username,
        Role = r.User.Role,
        EmployeeId = r.User.EmployeeId,
        EmployeeName = r.User.Employee?.Name,
        EmployeeCode = r.User.Employee?.EmployeeCode,
        Email = r.User.Employee?.Email,
        Note = r.Note,
        Status = r.Status,
        RequestedAt = DateTime.SpecifyKind(r.RequestedAt, DateTimeKind.Utc),
        ResolvedAt = r.ResolvedAt.HasValue ? DateTime.SpecifyKind(r.ResolvedAt.Value, DateTimeKind.Utc) : null,
        ResolvedBy = r.ResolvedBy
    };
}
