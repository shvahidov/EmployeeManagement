using Application.Interfaces;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public sealed class IntegrationTestFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName =
        $"workflow-tests-{Guid.NewGuid():N}";

    static IntegrationTestFactory()
    {
        // JWT/DataProtection не используются, но окружение должно быть
        // предсказуемым.
        Environment.SetEnvironmentVariable(
            "ASPNETCORE_ENVIRONMENT",
            "Development");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] =
                        "Host=localhost;Database=workflow-tests;"
                        + "Username=test;Password=test",
                    ["BootstrapAdmin:Email"] = string.Empty,
                    ["BootstrapAdmin:Password"] = string.Empty
                });
        });

        builder.ConfigureServices(services =>
        {
            RemoveRegistration(services, typeof(ApplicationDbContext));
            RemoveRegistration(services, typeof(IApplicationDbContext));

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(_databaseName));

            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<ApplicationDbContext>());
        });
    }

    private static void RemoveRegistration(
        IServiceCollection services,
        Type serviceType)
    {
        var descriptors = services
            .Where(descriptor =>
                descriptor.ServiceType == serviceType
                || descriptor.ServiceType == typeof(DbContextOptions)
                || (descriptor.ServiceType.IsGenericType
                    && descriptor.ServiceType.GetGenericTypeDefinition()
                    == typeof(DbContextOptions<>))
                || (descriptor.ServiceType.IsGenericType
                    && descriptor.ServiceType.GetGenericTypeDefinition()
                        .Namespace == "Microsoft.EntityFrameworkCore.Internal"))
            .ToList();

        foreach (var descriptor in descriptors)
        {
            services.Remove(descriptor);
        }
    }
}
