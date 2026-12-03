using System.Net;

namespace Tests;

public sealed class RateLimitingTests
    : IClassFixture<IntegrationTestFactory>
{
    private readonly IntegrationTestFactory _factory;

    public RateLimitingTests(IntegrationTestFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task LoginPage_IsRateLimitedPerIp()
    {
        using var client = _factory.CreateClient();

        // Политика "auth": 10 запросов в минуту на IP.
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var allowed = await client.GetAsync("/Account/Login");

            Assert.NotEqual(
                HttpStatusCode.TooManyRequests,
                allowed.StatusCode);
        }

        var blocked = await client.GetAsync("/Account/Login");

        Assert.Equal(
            HttpStatusCode.TooManyRequests,
            blocked.StatusCode);
    }
}
