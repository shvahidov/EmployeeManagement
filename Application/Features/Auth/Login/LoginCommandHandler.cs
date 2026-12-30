using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Auth.Login;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, AuthenticatedUser?>
{
    private const int MaxFailedAttempts = 5;
    private static readonly TimeSpan LockoutDuration =
        TimeSpan.FromMinutes(15);

    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher<User> _passwordHasher;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<AuthenticatedUser?> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(
                account => account.Email == email,
                cancellationToken);

        if (user is null || string.IsNullOrEmpty(user.PasswordHash))
        {
            return null;
        }

        var now = DateTimeOffset.UtcNow;

        if (IsLockedOut(user, now))
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            RecordFailedAttempt(user, now);
            await _context.SaveChangesAsync(cancellationToken);
            return null;
        }

        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;

        if (result == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.Password);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthenticatedUser(
            user.Id,
            user.Email,
            user.Role);
    }

    private static bool IsLockedOut(User user, DateTimeOffset now)
    {
        if (user.LockoutEndUtc is not DateTimeOffset lockoutEnd)
        {
            return false;
        }

        if (lockoutEnd > now)
        {
            return true;
        }

        user.LockoutEndUtc = null;
        user.FailedLoginAttempts = 0;

        return false;
    }

    private static void RecordFailedAttempt(User user, DateTimeOffset now)
    {
        user.FailedLoginAttempts++;

        if (user.FailedLoginAttempts >= MaxFailedAttempts)
        {
            user.LockoutEndUtc = now.Add(LockoutDuration);
        }
    }
}
