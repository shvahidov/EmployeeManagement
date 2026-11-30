namespace Application.Features.Positions.GetPositions;

public sealed record PositionListItem(
    Guid Id,
    string Name,
    string? Description);

public sealed class GetPositionsResponse
{
    public IReadOnlyList<PositionListItem> Positions { get; init; } = [];
}
