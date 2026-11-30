using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Positions.GetPositions;

public class GetPositionsQueryHandler
    : IRequestHandler<GetPositionsQuery, GetPositionsResponse>
{
    private readonly IApplicationDbContext _context;

    public GetPositionsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetPositionsResponse> Handle(
        GetPositionsQuery request,
        CancellationToken cancellationToken)
    {
        var positions = await _context.Positions
            .AsNoTracking()
            .OrderBy(position => position.Name)
            .Select(position => new PositionListItem(
                position.Id,
                position.Name,
                position.Description))
            .ToListAsync(cancellationToken);

        return new GetPositionsResponse
        {
            Positions = positions
        };
    }
}
