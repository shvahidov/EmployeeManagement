using Domain.Constants;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Management.CreateUser;

public class CreateUserRequest : IRequest<CreateUserResponse>
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string Role { get; set; } = UserRoles.User;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? MiddleName { get; set; }

    public string? Phone { get; set; }

    public DateOnly BirthDate { get; set; }

    public DateOnly HireDate { get; set; }

    public decimal Salary { get; set; }

    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    public Guid DepartmentId { get; set; }

    public Guid PositionId { get; set; }
}
