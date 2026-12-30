using System.Security.Claims;
using System.Threading.RateLimiting;
using Application.Common.Behaviors;
using Application.Features.Users.Management.CreateUser;
using Application.Features.Users.Management.GetUsers;
using Application.Features.Users.Management.Mappings;
using Application.Interfaces;
using Domain.Entities;
using FluentValidation;
using Infrastructure.Contexts;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAppDatabase(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddDbContextPool<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }

    public static IServiceCollection AddApplicationFeatures(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(GetUsersQuery).Assembly));
        services.AddAutoMapper(
            _ => { },
            typeof(UserMappingProfile).Assembly);
        services.AddValidatorsFromAssembly(
            typeof(CreateUserCommandValidator).Assembly);
        services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        return services;
    }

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

        context.ShouldRenew = true;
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
