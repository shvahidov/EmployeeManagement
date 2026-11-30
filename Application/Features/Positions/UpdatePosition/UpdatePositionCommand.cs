using MediatR;

namespace Application.Features.Positions.UpdatePosition;

public class UpdatePositionCommand : IRequest
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
