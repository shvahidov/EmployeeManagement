using Domain.Enums;
using MediatR;

namespace Application.Features.Employees.UpdateEmployee;

public class UpdateEmployeeRequest : IRequest<UpdateEmployeeResponse>
{
    public Guid Id { get; set; }

    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }

    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }

    public DateOnly BirthDate { get; set; }
    public DateOnly HireDate { get; set; }

    public decimal Salary { get; set; }
    public EmployeeStatus Status { get; set; }

    public Guid DepartmentId { get; set; }
    public Guid PositionId { get; set; }
}