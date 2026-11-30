using MediatR;

namespace Application.Features.Positions.DeletePosition;

public record DeletePositionCommand(Guid Id) : IRequest<bool>;
