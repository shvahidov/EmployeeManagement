using Application.Common.Pagination;
using Application.Features.Users.Management;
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
        var query = _context.Users
            .AsNoTracking()
            .Include(user => user.Department)
            .Include(user => user.Position)
            .AsQueryable();

        query = query.SearchByText(request.SearchTerm);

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
        var page = PageWindow.Create(
            request.PageIndex,
            request.PageSize,
            totalUsers);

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
            .Skip(page.Skip)
            .Take(page.PageSize)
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
            TotalPages = page.TotalPages,
            PageIndex = page.PageIndex
        };
    }
}
