using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Departments.UpdateDepartment;

public class UpdateDepartmentCommandHandler
    : IRequestHandler<UpdateDepartmentCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdateDepartmentCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task Handle(
        UpdateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        var department = await _context.Departments
            .SingleOrDefaultAsync(
                item => item.Id == request.Id,
                cancellationToken);

        if (department is null)
        {
            throw new KeyNotFoundException("Отдел не найден.");
        }

        department.Name = request.Name.Trim();
        department.Description = request.Description?.Trim();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
