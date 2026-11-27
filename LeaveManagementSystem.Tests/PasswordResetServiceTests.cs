using LeaveManagementSystem.Data;
using LeaveManagementSystem.DTOs;
using LeaveManagementSystem.Middleware;
using LeaveManagementSystem.Models;
using LeaveManagementSystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace LeaveManagementSystem.Tests;

public class PasswordResetServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var context = new ApplicationDbContext(options);
        var hasher = new PasswordHasher<User>();
        var user = new User { UserId = 1, Username = "priya", Role = "Employee" };
        user.PasswordHash = hasher.HashPassword(user, "Old@1234");
        context.Users.Add(user);
        context.SaveChanges();
        return context;
    }

    [Fact]
    public async Task Request_for_unknown_username_creates_nothing()
    {
        using var context = CreateContext();
        var service = new PasswordResetService(context);

        await service.RequestResetAsync(new ForgotPasswordDto { Username = "nobody" });

        Assert.Empty(context.PasswordResetRequests);
    }

    [Fact]
    public async Task Repeated_requests_keep_a_single_pending_request()
    {
        using var context = CreateContext();
        var service = new PasswordResetService(context);

        await service.RequestResetAsync(new ForgotPasswordDto { Username = " priya ", Note = "first" });
        await service.RequestResetAsync(new ForgotPasswordDto { Username = "priya", Note = "second" });

        var request = Assert.Single(context.PasswordResetRequests);
        Assert.Equal(PasswordResetStatus.Pending, request.Status);
        Assert.Equal("second", request.Note);
    }

    [Fact]
    public async Task Complete_sets_the_new_password_and_closes_the_request()
    {
        using var context = CreateContext();
        var service = new PasswordResetService(context);
        await service.RequestResetAsync(new ForgotPasswordDto { Username = "priya" });
        var id = context.PasswordResetRequests.Single().PasswordResetRequestId;

        var result = await service.CompleteAsync(id, "New@5678", "sai");

        Assert.Equal(PasswordResetStatus.Completed, result.Status);
        Assert.Equal("sai", result.ResolvedBy);
        var user = context.Users.Single();
        Assert.NotEqual(PasswordVerificationResult.Failed,
            new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, "New@5678"));

        // A request can only be handled once.
        await Assert.ThrowsAsync<ConflictException>(() => service.DismissAsync(id, "sai"));
    }

    [Fact]
    public async Task Dismiss_keeps_the_old_password()
    {
        using var context = CreateContext();
        var service = new PasswordResetService(context);
        await service.RequestResetAsync(new ForgotPasswordDto { Username = "priya" });
        var id = context.PasswordResetRequests.Single().PasswordResetRequestId;

        await service.DismissAsync(id, "sai");

        var user = context.Users.Single();
        Assert.NotEqual(PasswordVerificationResult.Failed,
            new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, "Old@1234"));
        Assert.Equal(PasswordResetStatus.Dismissed, context.PasswordResetRequests.Single().Status);
    }

    [Fact]
    public async Task Signing_in_cancels_a_pending_request()
    {
        using var context = CreateContext();
        var service = new PasswordResetService(context);
        await service.RequestResetAsync(new ForgotPasswordDto { Username = "priya" });

        await service.CancelPendingForUserAsync(1);

        Assert.Equal(PasswordResetStatus.Cancelled, context.PasswordResetRequests.Single().Status);
    }

    [Fact]
    public async Task Unknown_request_id_is_not_found()
    {
        using var context = CreateContext();
        var service = new PasswordResetService(context);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => service.CompleteAsync(999, "New@5678", "sai"));
    }
}
