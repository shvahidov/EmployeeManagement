using MediatR;

namespace Application.Features.Departments.DeleteDepartment;

public record DeleteDepartmentCommand(Guid Id) : IRequest<bool>;
