using Application.Features.Auth.Login;
using Application.Features.Auth.Users;
using Application.Features.Users.Management.DeleteUser;
using Domain.Constants;
using Infrastructure.Contexts;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public sealed class UserInvariantTests
{
    [Fact]
    public async Task FailedLoginAttemptsLockUserForFifteenMinutes()
    {
        using var factory = new IntegrationTestFactory();

        var user = await TestData.SeedUserAsync(
            factory,
            $"locked-{Guid.NewGuid():N}@test.local");

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        for (var attempt = 0; attempt < 5; attempt++)
        {
            var result = await mediator.Send(
                new LoginCommand(user.Email, "Incorrect1"));

            Assert.Null(result);
        }

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var stored = await context.Users
            .AsNoTracking()
            .SingleAsync(item => item.Id == user.Id);

        Assert.Equal(5, stored.FailedLoginAttempts);
        Assert.True(
            stored.LockoutEndUtc.HasValue
            && stored.LockoutEndUtc.Value > DateTimeOffset.UtcNow);
    }
    [Fact]
    public async Task LastAdminCannotBeDeleted()
    {
        using var factory = new IntegrationTestFactory();

        var admin = await TestData.SeedUserAsync(
            factory,
            $"admin-{Guid.NewGuid():N}@test.local",
            UserRoles.Admin);

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.Send(new DeleteUserCommand(admin.Id)));

        Assert.Contains("последнего администратора", exception.Message);

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        Assert.True(await context.Users.AnyAsync(user => user.Id == admin.Id));
    }

    [Fact]
    public async Task LastAdminCannotBeDemoted()
    {
        using var factory = new IntegrationTestFactory();

        var admin = await TestData.SeedUserAsync(
            factory,
            $"admin-{Guid.NewGuid():N}@test.local",
            UserRoles.Admin);

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.Send(
                new ChangeUserRoleCommand(admin.Id, UserRoles.User)));

        Assert.Contains("последнего администратора", exception.Message);

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var stored = await context.Users
            .AsNoTracking()
            .SingleAsync(user => user.Id == admin.Id);

        Assert.Equal(UserRoles.Admin, stored.Role);
    }

    [Fact]
    public async Task AdminCanBeDemotedWhenAnotherAdminExists()
    {
        using var factory = new IntegrationTestFactory();

        var first = await TestData.SeedUserAsync(
            factory,
            $"admin-one-{Guid.NewGuid():N}@test.local",
            UserRoles.Admin);
        var second = await TestData.SeedUserAsync(
            factory,
            $"admin-two-{Guid.NewGuid():N}@test.local",
            UserRoles.Admin);

        using var scope = factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        await mediator.Send(
            new ChangeUserRoleCommand(first.Id, UserRoles.User));

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var demoted = await context.Users
            .AsNoTracking()
            .SingleAsync(user => user.Id == first.Id);

        Assert.Equal(UserRoles.User, demoted.Role);
        Assert.Equal(UserRoles.Admin, second.Role);
    }
}
