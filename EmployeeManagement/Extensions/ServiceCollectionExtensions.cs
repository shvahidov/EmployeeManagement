using System.Security.Claims;
using System.Threading.RateLimiting;
using Application.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    private const string ValidatedAtClaimType = "wf:validated_at";

    private static readonly TimeSpan ClaimsRefreshInterval =
        TimeSpan.FromMinutes(5);

    public static IServiceCollection AddAppAuthentication(
        this IServiceCollection services,
        bool isDevelopment)
    {
        services
            .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;
                options.Cookie.Name = ".WorkFlow.Auth";
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = isDevelopment
                    ? CookieSecurePolicy.SameAsRequest
                    : CookieSecurePolicy.Always;
                options.Events.OnValidatePrincipal = ValidatePrincipalAsync;
            });

        return services;
    }

    private static async Task ValidatePrincipalAsync(
        CookieValidatePrincipalContext context)
    {
        var userIdValue = context.Principal?
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            await RejectPrincipalAsync(context);
            return;
        }

        var identity = context.Principal?.Identity as ClaimsIdentity;

        if (identity is null)
        {
            await RejectPrincipalAsync(context);
            return;
        }

        // Роль и email берутся из БД не на каждый запрос, а раз в
        // ClaimsRefreshInterval. Удалённая учётная запись всё равно
        // теряет сессию, а изменения применяются с задержкой до TTL.
        if (WasValidatedRecently(identity))
        {
            return;
        }

        var dbContext = context.HttpContext.RequestServices
            .GetRequiredService<IApplicationDbContext>();

        var user = await dbContext.Users.AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == userId);

        if (user is null)
        {
            await RejectPrincipalAsync(context);
            return;
        }

        ReplaceClaim(identity, ClaimTypes.Name, user.Email);
        ReplaceClaim(identity, ClaimTypes.Email, user.Email);
        ReplaceClaim(identity, ClaimTypes.Role, user.Role);
        ReplaceClaim(
            identity,
            ValidatedAtClaimType,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString());

        context.ShouldRenew = true;
    }

    private static bool WasValidatedRecently(ClaimsIdentity identity)
    {
        var value = identity.FindFirst(ValidatedAtClaimType)?.Value;

        if (!long.TryParse(value, out var unixSeconds))
        {
            return false;
        }

        var validatedAt = DateTimeOffset.FromUnixTimeSeconds(unixSeconds);

        return DateTimeOffset.UtcNow - validatedAt < ClaimsRefreshInterval;
    }

    private static void ReplaceClaim(
        ClaimsIdentity identity,
        string claimType,
        string value)
    {
        var existing = identity.FindFirst(claimType);

        if (string.Equals(existing?.Value, value, StringComparison.Ordinal))
        {
            return;
        }

        if (existing is not null)
        {
            identity.RemoveClaim(existing);
        }

        identity.AddClaim(new Claim(claimType, value));
    }

    private static async Task RejectPrincipalAsync(
        CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();

        await context.HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }

    public static IServiceCollection AddAppRateLimiting(
        this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode =
                StatusCodes.Status429TooManyRequests;

            options.AddPolicy("auth", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 10,
                        Window = TimeSpan.FromMinutes(1),
                        QueueLimit = 0
                    }));
        });

        return services;
    }
}
