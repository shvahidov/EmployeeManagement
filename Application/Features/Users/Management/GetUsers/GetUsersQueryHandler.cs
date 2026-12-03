using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.GetUsers;

public class GetUsersQueryHandler
    : IRequestHandler<GetUsersQuery, GetUsersResponse>
{
    private readonly IApplicationDbContext _context;

    public GetUsersQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetUsersResponse> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);

        var query = _context.Users
            .AsNoTracking()
            .Include(user => user.Department)
            .Include(user => user.Position)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();

            query = query.Where(user =>
                user.Email.ToLower().Contains(term)
                || (user.FirstName != null
                    && user.FirstName.ToLower().Contains(term))
                || (user.LastName != null
                    && user.LastName.ToLower().Contains(term))
                || (user.MiddleName != null
                    && user.MiddleName.ToLower().Contains(term)));
        }

        if (request.DepartmentId.HasValue)
        {
            query = query.Where(user =>
                user.DepartmentId == request.DepartmentId.Value);
        }

        if (request.PositionId.HasValue)
        {
            query = query.Where(user =>
                user.PositionId == request.PositionId.Value);
        }

        if (request.Status.HasValue)
        {
            query = query.Where(user =>
                user.Status == request.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            query = query.Where(user => user.Role == request.Role);
        }

        var totalUsers = await query.CountAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
            totalUsers / (double)pageSize);

        if (totalPages > 0 && pageIndex > totalPages)
        {
            pageIndex = totalPages;
        }

        query = request.SortOrder switch
        {
            "lastName_desc" => query
                .OrderByDescending(user => user.LastName)
                .ThenBy(user => user.FirstName),

            "firstName" => query
                .OrderBy(user => user.FirstName)
                .ThenBy(user => user.LastName),

            "firstName_desc" => query
                .OrderByDescending(user => user.FirstName)
                .ThenBy(user => user.LastName),

            "email" => query.OrderBy(user => user.Email),

            "email_desc" => query.OrderByDescending(user => user.Email),

            "department" => query
                .OrderBy(user => user.Department!.Name)
                .ThenBy(user => user.LastName),

            "position" => query
                .OrderBy(user => user.Position!.Name)
                .ThenBy(user => user.LastName),

            "role" => query
                .OrderBy(user => user.Role)
                .ThenBy(user => user.LastName),

            _ => query
                .OrderBy(user => user.LastName)
                .ThenBy(user => user.FirstName)
        };

        var users = await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new GetUsersResponse
        {
            Users = users
                .Select(user => new ManagedUserListItem(
                    user.Id,
                    user.Email,
                    user.Role,
                    user.FirstName,
                    user.LastName,
                    user.MiddleName,
                    user.Department?.Name ?? "—",
                    user.Position?.Name ?? "—",
                    user.Status,
                    user.HasEmployeeProfile))
                .ToList(),
            TotalUsers = totalUsers,
            TotalPages = totalPages,
            PageIndex = pageIndex
        };
    }
}
