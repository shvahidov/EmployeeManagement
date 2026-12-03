using Application.Interfaces;
using Domain.Constants;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.DeleteUser;

public sealed class DeleteUserCommandHandler
    : IRequestHandler<DeleteUserCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteUserCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        DeleteUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                item => item.Id == request.Id,
                cancellationToken);

        if (user is null)
        {
            return false;
        }

        if (user.Role == UserRoles.Admin)
        {
            var hasAnotherAdmin = await _context.Users
                .AsNoTracking()
                .AnyAsync(
                    item => item.Id != user.Id
                            && item.Role == UserRoles.Admin,
                    cancellationToken);

            if (!hasAnotherAdmin)
            {
                throw new InvalidOperationException(
                    "Нельзя удалить последнего администратора.");
            }
        }

        _context.Users.Remove(user);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
