using Domain.Enums;

namespace Application.Features.Users.Management.GetColleagues;

public sealed record ColleagueListItem(
    Guid Id,
    string FullName,
    string Email,
    string? Phone,
    string DepartmentName,
    string PositionName,
    EmployeeStatus Status);

public sealed class GetColleaguesResponse
{
    public IReadOnlyList<ColleagueListItem> Colleagues { get; init; } = [];

    public int TotalColleagues { get; init; }

    public int TotalPages { get; init; }

    public int PageIndex { get; init; }
}
