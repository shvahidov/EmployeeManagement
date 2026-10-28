using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Employees.GetEmployee;

public class GetEmployees
    : IRequestHandler<GetEmployeesRequest, GetEmployeesResponse>
{
    private readonly IApplicationDbContext _context;

    public GetEmployees(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetEmployeesResponse> Handle(
        GetEmployeesRequest request,
        CancellationToken cancellationToken)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);

        var query = _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .AsQueryable();

        // Поиск по имени, фамилии и Email.
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();

            query = query.Where(e =>
                e.FirstName.ToLower().Contains(term)
                || e.LastName.ToLower().Contains(term)
                || e.Email.ToLower().Contains(term));
        }

        // Фильтр по отделу.
        if (request.DepartmentId.HasValue)
        {
            query = query.Where(e =>
                e.DepartmentId == request.DepartmentId.Value);
        }

        // Фильтр по должности.
        if (request.PositionId.HasValue)
        {
            query = query.Where(e =>
                e.PositionId == request.PositionId.Value);
        }

        // Фильтр по статусу.
        if (request.Status.HasValue)
        {
            query = query.Where(e =>
                e.Status == request.Status.Value);
        }

        var totalEmployees = await query.CountAsync(
            cancellationToken);

        var totalPages = (int)Math.Ceiling(
            totalEmployees / (double)pageSize);

        if (totalPages > 0 && pageIndex > totalPages)
        {
            pageIndex = totalPages;
        }

        // Сортировка.
        query = request.SortOrder switch
        {
            "lastName_desc" => query
                .OrderByDescending(e => e.LastName)
                .ThenBy(e => e.FirstName),

            "firstName" => query
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName),

            "firstName_desc" => query
                .OrderByDescending(e => e.FirstName)
                .ThenBy(e => e.LastName),

            "email" => query.OrderBy(e => e.Email),

            "email_desc" => query.OrderByDescending(e => e.Email),

            "department" => query
                .OrderBy(e => e.Department!.Name)
                .ThenBy(e => e.LastName),

            "position" => query
                .OrderBy(e => e.Position!.Name)
                .ThenBy(e => e.LastName),

            _ => query
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
        };

        var employees = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new GetEmployeesResponse
        {
            Employees = employees,
            TotalEmployees = totalEmployees,
            TotalPages = totalPages,
            PageIndex = pageIndex
        };
    }
}