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
    public async Task LastAdmin_CannotBeDeleted()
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
    public async Task LastAdmin_CannotBeDemoted()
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
    public async Task Admin_CanBeDemoted_WhenAnotherAdminExists()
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
