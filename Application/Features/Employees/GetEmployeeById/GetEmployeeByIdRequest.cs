using Domain.Entities;
using MediatR;

namespace Application.Features.Employees.GetEmployeeById;

public class GetEmployeeByIdRequest : IRequest<Employee?>
{
    public Guid Id { get; set; }
}