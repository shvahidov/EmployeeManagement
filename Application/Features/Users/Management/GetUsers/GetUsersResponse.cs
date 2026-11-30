using Domain.Enums;

namespace Application.Features.Users.Management.GetUsers;

public sealed record ManagedUserListItem(
    Guid Id,
    string Email,
    string Role,
    string? FirstName,
    string? LastName,
    string? MiddleName,
    string DepartmentName,
    string PositionName,
    EmployeeStatus? Status,
    bool HasEmployeeProfile);

public class GetUsersResponse
{
    public List<ManagedUserListItem> Users { get; set; } = [];

    public int TotalUsers { get; set; }

    public int TotalPages { get; set; }

    public int PageIndex { get; set; }
}
