using Application.Features.Auth.Register;
using Application.Features.Users.Management.CreateUser;
using Application.Features.Users.Management.UpdateUser;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace Tests;

public sealed class EmailUniquenessTests
    : IClassFixture<IntegrationTestFactory>
{
    private readonly IntegrationTestFactory _factory;

    public EmailUniquenessTests(IntegrationTestFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Registration_RejectsDuplicateEmail()
    {
        var email = $"duplicate-{Guid.NewGuid():N}@test.local";
        await TestData.SeedUserAsync(_factory, email);

        using var scope = _factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => mediator.Send(
                new RegisterCommand(
                    email.ToUpperInvariant(),
                    TestData.Password,
                    "Пользователь",
                    "Тест",
                    null,
                    "+7 900 000-00-00",
                    new DateOnly(1990, 1, 1))));
    }

    [Fact]
    public async Task CreateUser_ValidationRejectsDuplicateEmail()
    {
        var email = $"create-{Guid.NewGuid():N}@test.local";
        await TestData.SeedUserAsync(_factory, email);

        using var scope = _factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => mediator.Send(
                new CreateUserCommand
                {
                    Email = email.ToUpperInvariant(),
                    Password = TestData.Password,
                    FirstName = "Тест",
                    LastName = "Пользователь",
                    BirthDate = new DateOnly(1990, 1, 1),
                    HireDate = new DateOnly(2020, 1, 1),
                    Salary = 1000,
                    Status = EmployeeStatus.Active,
                    DepartmentId = Guid.NewGuid(),
                    PositionId = Guid.NewGuid()
                }));

        Assert.Contains(
            exception.Errors,
            error => error.ErrorMessage.Contains(
                "email уже существует",
                StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task UpdateUser_ValidationRejectsAnotherUsersEmail()
    {
        var firstEmail = $"first-{Guid.NewGuid():N}@test.local";
        var secondEmail = $"second-{Guid.NewGuid():N}@test.local";

        await TestData.SeedUserAsync(_factory, firstEmail);
        var second = await TestData.SeedUserAsync(_factory, secondEmail);

        using var scope = _factory.Services.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

        var exception = await Assert.ThrowsAsync<ValidationException>(
            () => mediator.Send(
                new UpdateUserCommand
                {
                    Id = second.Id,
                    Email = firstEmail,
                    FirstName = "Тест",
                    LastName = "Пользователь",
                    BirthDate = new DateOnly(1990, 1, 1),
                    HireDate = new DateOnly(2020, 1, 1),
                    Salary = 1000,
                    Status = EmployeeStatus.Active,
                    DepartmentId = Guid.NewGuid(),
                    PositionId = Guid.NewGuid()
                }));

        Assert.Contains(
            exception.Errors,
            error => error.ErrorMessage.Contains(
                "email уже существует",
                StringComparison.OrdinalIgnoreCase));
    }
}
