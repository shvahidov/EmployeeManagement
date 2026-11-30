using MediatR;

namespace Application.Features.Departments.UpdateDepartment;

public class UpdateDepartmentCommand : IRequest
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }
}
