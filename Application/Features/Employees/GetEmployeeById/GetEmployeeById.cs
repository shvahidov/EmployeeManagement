using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Employees.GetEmployeeById;

public class GetEmployeeById
    : IRequestHandler<GetEmployeeByIdRequest, Employee?>
{
    private readonly IApplicationDbContext _context;

    public GetEmployeeById(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Employee?> Handle(
        GetEmployeeByIdRequest request,
        CancellationToken cancellationToken)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .FirstOrDefaultAsync(
                e => e.Id == request.Id,
                cancellationToken);
    }
}