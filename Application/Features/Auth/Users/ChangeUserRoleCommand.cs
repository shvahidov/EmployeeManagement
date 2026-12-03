using Domain.Constants;
using FluentValidation;
using MediatR;

namespace Application.Features.Auth.Users;

public sealed record ChangeUserRoleCommand(Guid UserId, string Role)
    : IRequest;

public sealed class ChangeUserRoleCommandValidator
    : AbstractValidator<ChangeUserRoleCommand>
{
    public ChangeUserRoleCommandValidator()
    {
        RuleFor(command => command.UserId)
            .NotEmpty();

        RuleFor(command => command.Role)
            .Must(UserRoles.IsValid)
            .WithMessage("Выбрана неизвестная роль.");
    }
}
