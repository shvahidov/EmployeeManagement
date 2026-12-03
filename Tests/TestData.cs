using System.Net;
using System.Text.RegularExpressions;
using Domain.Entities;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

internal static partial class TestData
{
    public const string Password = "Password1";

    public static readonly Regex AntiforgeryTokenPattern = new(
        "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"",
        RegexOptions.Compiled);

    public static async Task<User> SeedUserAsync(
        IntegrationTestFactory factory,
        string email,
        string role = Domain.Constants.UserRoles.User,
        string? firstName = "Тест",
        string? lastName = "Пользователь")
    {
        using var scope = factory.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();
        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<User>>();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Role = role,
            FirstName = firstName,
            LastName = lastName,
            Status = Domain.Enums.EmployeeStatus.Active
        };

        user.PasswordHash = hasher.HashPassword(user, Password);

        context.Users.Add(user);
        await context.SaveChangesAsync();

        return user;
    }

    public static async Task<HttpResponseMessage> SignInAsync(
        HttpClient client,
        string email,
        string password = Password)
    {
        var token = await GetAntiforgeryTokenAsync(client);

        return await client.PostAsync(
            "/Account/Login",
            new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["Input.Email"] = email,
                    ["Input.Password"] = password,
                    ["Input.RememberMe"] = "false",
                    ["__RequestVerificationToken"] = token
                }));
    }

    public static async Task<string> GetAntiforgeryTokenAsync(
        HttpClient client)
    {
        var response = await client.GetAsync("/Account/Login");

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var match = AntiforgeryTokenPattern.Match(content);

        if (!match.Success)
        {
            throw new InvalidOperationException(
                "Antiforgery-токен не найден на странице входа.");
        }

        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }
}
