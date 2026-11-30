using Application.Common.Behaviors;
using Application.Features.Users.Management.CreateUser;
using Application.Features.Users.Management.GetUsers;
using Application.Features.Users.Management.Mappings;
using Application.Interfaces;
using Domain.Constants;
using Domain.Entities;
using FluentValidation;
using Infrastructure.Contexts;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Presentation.Extensions;
using Presentation.Middleware;
using Presentation.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Departments", UserRoles.Admin);
    options.Conventions.AuthorizeFolder("/Positions", UserRoles.Admin);
    options.Conventions.AuthorizeFolder("/Statistics", UserRoles.Admin);
    options.Conventions.AuthorizeFolder("/Admin", UserRoles.Admin);
    options.Conventions.AuthorizeFolder("/Colleagues");
    options.Conventions.AuthorizeFolder("/Profile");
});

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Строка подключения \"DefaultConnection\" не настроена. "
        + "Задайте её в appsettings.Development.json, "
        + "в user secrets или в переменной окружения "
        + "ConnectionStrings__DefaultConnection.");
}

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddDbContextPool<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IApplicationDbContext>(provider =>
    provider.GetRequiredService<ApplicationDbContext>());

builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetUsers).Assembly));

builder.Services.AddAutoMapper(
    _ => { },
    typeof(UserMappingProfile).Assembly);

builder.Services.AddValidatorsFromAssembly(
    typeof(CreateUserRequestValidator).Assembly);

builder.Services.AddTransient(
    typeof(IPipelineBehavior<,>),
    typeof(ValidationBehavior<,>));

builder.Services.AddAppAuthentication(builder.Environment.IsDevelopment());
builder.Services.AddAppRateLimiting();
builder.Services.AddResponseCompression();
builder.Services.AddHostedService<StartupWarmup>();
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(
        UserRoles.Admin,
        policy => policy.RequireRole(UserRoles.Admin));
});

var app = builder.Build();

await AdminBootstrap.SeedAsync(
    app.Services,
    app.Configuration,
    app.Logger);

app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();
