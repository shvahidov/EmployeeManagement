using MediatR;

namespace Application.Features.Positions.CreatePosition;

public class CreatePositionCommand : IRequest<Guid>
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
