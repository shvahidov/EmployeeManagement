using Application.Interfaces;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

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

public sealed class ChangeUserRoleCommandHandler
    : IRequestHandler<ChangeUserRoleCommand>
{
    private readonly IApplicationDbContext _context;

    public ChangeUserRoleCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(
        ChangeUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users.FirstOrDefaultAsync(
            item => item.Id == request.UserId,
            cancellationToken);

        if (user is null)
        {
            throw new KeyNotFoundException("Пользователь не найден.");
        }

        if (user.Role == request.Role)
        {
            return;
        }

        if (user.Role == UserRoles.Admin && request.Role != UserRoles.Admin)
        {
            var hasAnotherAdmin = await _context.Users
                .AsNoTracking()
                .AnyAsync(
                    item => item.Id != user.Id && item.Role == UserRoles.Admin,
                    cancellationToken);

            if (!hasAnotherAdmin)
            {
                throw new InvalidOperationException(
                    "Нельзя изменить роль последнего администратора.");
            }
        }

        user.Role = request.Role;
        await _context.SaveChangesAsync(cancellationToken);
    }
}
