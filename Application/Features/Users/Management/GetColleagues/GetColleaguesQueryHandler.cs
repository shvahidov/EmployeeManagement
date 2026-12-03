using Application.Interfaces;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.GetColleagues;

public class GetColleaguesQueryHandler
    : IRequestHandler<GetColleaguesQuery, GetColleaguesResponse>
{
    private readonly IApplicationDbContext _context;

    public GetColleaguesQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetColleaguesResponse> Handle(
        GetColleaguesQuery request,
        CancellationToken cancellationToken)
    {
        var pageSize = Math.Clamp(request.PageSize, 1, 100);
        var pageIndex = Math.Max(request.PageIndex, 1);

        var query = _context.Users
            .AsNoTracking()
            .Include(user => user.Department)
            .Include(user => user.Position)
            .Where(user =>
                user.FirstName != null
                && user.LastName != null)
            .AsQueryable();

        if (request.DepartmentId is Guid departmentId)
        {
            query = query.Where(
                user => user.DepartmentId == departmentId);
        }

        if (request.OnlyActive)
        {
            query = query.Where(user => user.Status == EmployeeStatus.Active);
        }

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.Trim().ToLower();

            query = query.Where(user =>
                user.FirstName!.ToLower().Contains(term)
                || user.LastName!.ToLower().Contains(term)
                || (user.MiddleName != null
                    && user.MiddleName.ToLower().Contains(term))
                || user.Email.Contains(term)
                || (user.Phone != null
                    && user.Phone.Contains(term)));
        }

        var totalColleagues = await query.CountAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling(
            totalColleagues / (double)pageSize);

        if (totalPages > 0 && pageIndex > totalPages)
        {
            pageIndex = totalPages;
        }

        var users = await query
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var colleagues = users
            .Select(user => new ColleagueListItem(
                user.Id,
                BuildFullName(user),
                user.Email,
                user.Phone,
                user.Department?.Name ?? "—",
                user.Position?.Name ?? "—",
                user.Status ?? EmployeeStatus.Active))
            .ToList();

        return new GetColleaguesResponse
        {
            Colleagues = colleagues,
            TotalColleagues = totalColleagues,
            TotalPages = totalPages,
            PageIndex = pageIndex
        };
    }

    private static string BuildFullName(Domain.Entities.User user)
    {
        var parts = new[]
        {
            user.LastName,
            user.FirstName,
            user.MiddleName
        };

        return string.Join(
            " ",
            parts.Where(part => !string.IsNullOrWhiteSpace(part)));
    }
}
