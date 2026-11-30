using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Management.GetUsers;

public class GetUsersRequest : IRequest<GetUsersResponse>
{
    public string? SearchTerm { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid? PositionId { get; set; }

    public EmployeeStatus? Status { get; set; }

    public string? Role { get; set; }

    public string SortOrder { get; set; } = "lastName";

    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;
}
