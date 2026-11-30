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

        var users = await query
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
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

        return new GetColleaguesResponse { Colleagues = colleagues };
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
