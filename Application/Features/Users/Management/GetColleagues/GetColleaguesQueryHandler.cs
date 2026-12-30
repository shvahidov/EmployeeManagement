using Application.Common.Pagination;
using Application.Features.Users.Management;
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

        if (request.OnlyActive)
        {
            query = query.Where(user => user.Status == EmployeeStatus.Active);
        }

        query = query.SearchByText(request.SearchTerm, includePhone: true);

        var totalColleagues = await query.CountAsync(cancellationToken);
        var page = PageWindow.Create(
            request.PageIndex,
            request.PageSize,
            totalColleagues);

        var users = await query
            .OrderBy(user => user.LastName)
            .ThenBy(user => user.FirstName)
            .Skip(page.Skip)
            .Take(page.PageSize)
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
            TotalPages = page.TotalPages,
            PageIndex = page.PageIndex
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
