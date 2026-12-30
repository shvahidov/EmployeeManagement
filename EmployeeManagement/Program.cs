using System.Globalization;
using Domain.Constants;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Localization;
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

builder.Services.AddAppDatabase(connectionString);
builder.Services.AddApplicationFeatures();

var russianCulture = (CultureInfo)CultureInfo.GetCultureInfo("ru-RU").Clone();

// HTML <input type="number"> отправляет точку как десятичный
// разделитель, поэтому принимаем её наравне с русской запятой при
// разборе форм, сохраняя русские правила отображения чисел и дат.
russianCulture.NumberFormat.NumberDecimalSeparator = ".";
russianCulture.NumberFormat.CurrencyDecimalSeparator = ".";

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture(russianCulture);
    options.SupportedCultures = [russianCulture];
    options.SupportedUICultures = [russianCulture];
});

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

await using (var migrationScope = app.Services.CreateAsyncScope())
{
    var dbContext = migrationScope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
}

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
app.UseRequestLocalization();
app.UseResponseCompression();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();

app.Run();

public partial class Program
{
}
