using MediatR;

namespace Application.Features.Positions.GetPositions;

public record GetPositionsQuery : IRequest<GetPositionsResponse>;
