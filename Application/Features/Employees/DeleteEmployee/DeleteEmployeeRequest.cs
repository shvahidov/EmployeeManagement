using MediatR;

namespace Application.Features.Employees.DeleteEmployee;

public class DeleteEmployeeRequest : IRequest<bool>
{
    public Guid Id { get; set; }
}