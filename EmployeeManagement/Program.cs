using Application.Common.Behaviors;
using Application.Features.Employees.CreateEmployee;
using Application.Features.Employees.GetEmployee;
using Application.Features.Employees.Mappings;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using FluentValidation;
using Infrastructure.Contexts;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Middleware;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Employees");
    options.Conventions.AuthorizeFolder("/Departments");
    options.Conventions.AuthorizeFolder("/Positions");
    options.Conventions.AuthorizeFolder("/Admin");
});

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetEmployees).Assembly));

builder.Services.AddAutoMapper(
    _ => { },
    typeof(EmployeeMappingProfile).Assembly);

builder.Services.AddValidatorsFromAssembly(
    typeof(CreateEmployeeRequestValidator).Assembly);

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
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
            var roleClaim = identity?.FindFirst(ClaimTypes.Role);

            if (identity is not null
                && !string.Equals(
                    roleClaim?.Value,
                    user.Role,
                    StringComparison.Ordinal))
            {
                if (roleClaim is not null)
                {
                    identity.RemoveClaim(roleClaim);
                }

                identity.AddClaim(new Claim(ClaimTypes.Role, user.Role));
                context.ShouldRenew = true;
            }
        };
    });

builder.Services.AddAuthorization();
var app = builder.Build();
app.UseMiddleware<GlobalExceptionMiddleware>();
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
