using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Tests;

public sealed class PageAccessTests
    : IClassFixture<IntegrationTestFactory>
{
    private readonly IntegrationTestFactory _factory;

    public PageAccessTests(IntegrationTestFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HomePage_IsAvailableAnonymously()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(
            "WorkFlow",
            await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task LoginAndRegisterPages_AreAvailableAnonymously()
    {
        using var client = _factory.CreateClient();

        var login = await client.GetAsync("/Account/Login");
        var register = await client.GetAsync("/Account/Register");

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        Assert.Equal(HttpStatusCode.OK, register.StatusCode);
        Assert.Contains(
            "Вход в систему",
            await login.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task AdminPages_RedirectAnonymousUsersToLogin()
    {
        using var client = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

        var response = await client.GetAsync("/Admin/Users");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(
            "/Account/Login",
            response.Headers.Location?.OriginalString);
    }
}
