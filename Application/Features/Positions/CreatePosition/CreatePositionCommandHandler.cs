using Application.Interfaces;
using Domain.Entities;
using MediatR;

namespace Application.Features.Positions.CreatePosition;

public class CreatePositionCommandHandler
    : IRequestHandler<CreatePositionCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public CreatePositionCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(
        CreatePositionCommand request,
        CancellationToken cancellationToken)
    {
        var position = new Position
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        _context.Positions.Add(position);

        await _context.SaveChangesAsync(cancellationToken);

        return position.Id;
    }
}
