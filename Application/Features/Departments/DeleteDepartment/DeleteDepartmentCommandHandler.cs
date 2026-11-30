using Application.Interfaces;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Departments.DeleteDepartment;

public class DeleteDepartmentCommandHandler
    : IRequestHandler<DeleteDepartmentCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public DeleteDepartmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(
        DeleteDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        var department = await _context.Departments
            .SingleOrDefaultAsync(
                item => item.Id == request.Id,
                cancellationToken);

        if (department is null)
        {
            return false;
        }

        var hasEmployees = await _context.Users
            .AnyAsync(
                user => user.DepartmentId == request.Id,
                cancellationToken);

        if (hasEmployees)
        {
            throw new ValidationException(
            [
                new ValidationFailure(
                    nameof(request.Id),
                    "Нельзя удалить отдел, в котором есть сотрудники. "
                    + "Сначала переведите сотрудников в другой отдел.")
            ]);
        }

        _context.Departments.Remove(department);

        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
