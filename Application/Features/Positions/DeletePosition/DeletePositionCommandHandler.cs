using Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Positions.DeletePosition;

public class DeletePositionCommandHandler
    : IRequestHandler<DeletePositionCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeletePositionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        DeletePositionCommand request,
        CancellationToken cancellationToken)
    {
        var position = await _context.Positions
            .SingleOrDefaultAsync(
                item => item.Id == request.Id,
                cancellationToken);

        if (position is null)
        {
            return false;
        }

        var hasEmployees = await _context.Users
            .AnyAsync(
                user => user.PositionId == request.Id,
                cancellationToken);

        if (hasEmployees)
        {
            throw new ValidationException(
            [
                new ValidationFailure(
                    nameof(request.Id),
                    "Нельзя удалить должность, которая назначена сотрудникам. "
                    + "Сначала измените должность у сотрудников.")
            ]);
        }

        _context.Positions.Remove(position);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
