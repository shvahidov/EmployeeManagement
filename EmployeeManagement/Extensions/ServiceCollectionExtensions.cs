using System.Threading.RateLimiting;
using Domain.Entities;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Presentation.Extensions;

public static class ServiceCollectionExtensions
{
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
                options.Events.OnValidatePrincipal = async context =>
                {
                    var userIdValue = context.Principal?
                        .FindFirstValue(ClaimTypes.NameIdentifier);

                    if (!Guid.TryParse(userIdValue, out var userId))
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme);
                        return;
                    }

                    var dbContext = context.HttpContext.RequestServices
                        .GetRequiredService<ApplicationDbContext>();
                    var user = await dbContext.Users.AsNoTracking()
                        .SingleOrDefaultAsync(item => item.Id == userId);

                    if (user is null)
                    {
                        context.RejectPrincipal();
                        await context.HttpContext.SignOutAsync(
                            CookieAuthenticationDefaults.AuthenticationScheme);
                        return;
                    }

                    var identity = context.Principal?.Identity as ClaimsIdentity;

                    if (identity is null)
                    {
                        return;
                    }

                    var shouldRenew = false;

                    var nameClaim = identity.FindFirst(ClaimTypes.Name);
                    var emailClaim = identity.FindFirst(ClaimTypes.Email);

                    if (!string.Equals(
                            nameClaim?.Value,
                            user.Email,
                            StringComparison.Ordinal)
                        || !string.Equals(
                            emailClaim?.Value,
                            user.Email,
                            StringComparison.Ordinal))
                    {
                        if (nameClaim is not null)
                        {
                            identity.RemoveClaim(nameClaim);
                        }

                        if (emailClaim is not null)
                        {
                            identity.RemoveClaim(emailClaim);
                        }

                        identity.AddClaim(new Claim(ClaimTypes.Name, user.Email));
                        identity.AddClaim(new Claim(ClaimTypes.Email, user.Email));
                        shouldRenew = true;
                    }

                    var roleClaim = identity.FindFirst(ClaimTypes.Role);

                    if (!string.Equals(
                            roleClaim?.Value,
                            user.Role,
                            StringComparison.Ordinal))
                    {
                        if (roleClaim is not null)
                        {
                            identity.RemoveClaim(roleClaim);
                        }

                        identity.AddClaim(new Claim(ClaimTypes.Role, user.Role));
                        shouldRenew = true;
                    }

                    if (shouldRenew)
                    {
                        context.ShouldRenew = true;
                    }
                };
            });

        return services;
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
