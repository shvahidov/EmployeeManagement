using MediatR;

namespace Application.Features.Departments.GetDepartments;

public record GetDepartmentsQuery : IRequest<GetDepartmentsResponse>;
