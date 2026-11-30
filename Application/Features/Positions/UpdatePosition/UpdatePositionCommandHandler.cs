using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Positions.UpdatePosition;

public class UpdatePositionCommandHandler
    : IRequestHandler<UpdatePositionCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdatePositionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(
        UpdatePositionCommand request,
        CancellationToken cancellationToken)
    {
        var position = await _context.Positions
            .SingleOrDefaultAsync(
                item => item.Id == request.Id,
                cancellationToken);

        if (position is null)
        {
            throw new KeyNotFoundException("Должность не найдена.");
        }

        position.Name = request.Name.Trim();
        position.Description = request.Description?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
