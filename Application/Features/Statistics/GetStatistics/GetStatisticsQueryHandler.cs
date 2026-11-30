using Application.Interfaces;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Statistics.GetStatistics;

public class GetStatisticsQueryHandler
    : IRequestHandler<GetStatisticsQuery, GetStatisticsResponse>
{
    private const int MonthsBack = 12;

    private readonly IApplicationDbContext _context;

    public GetStatisticsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetStatisticsResponse> Handle(
        GetStatisticsQuery request,
        CancellationToken cancellationToken)
    {
        var employees = _context.Users
            .AsNoTracking()
            .Where(user =>
                user.FirstName != null
                && user.LastName != null);

        var totalEmployees = await employees.CountAsync(cancellationToken);

        var activeEmployees = await employees.CountAsync(
            user => user.Status == EmployeeStatus.Active,
            cancellationToken);

        var totalDepartments = await _context.Departments
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var totalPositions = await _context.Positions
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var averageSalary = totalEmployees == 0
            ? 0m
            : await employees.AverageAsync(
                user => user.Salary ?? 0m,
                cancellationToken);

        decimal? activePayroll = null;

        if (request.IncludePayroll)
        {
            activePayroll = await employees
                .Where(user => user.Status == EmployeeStatus.Active)
                .SumAsync(
                    user => user.Salary ?? 0m,
                    cancellationToken);
        }

        var departmentGroups = await employees
            .GroupBy(user => user.Department!.Name)
            .Select(group => new
            {
                Name = group.Key,
                Count = group.Count()
            })
            .ToListAsync(cancellationToken);

        var byDepartment = departmentGroups
            .Select(group => new DepartmentDistribution(
                group.Name,
                group.Count))
            .OrderByDescending(item => item.EmployeesCount)
            .ToList();

        var positionGroups = await employees
            .GroupBy(user => user.Position!.Name)
            .Select(group => new
            {
                Name = group.Key,
                Count = group.Count()
            })
            .ToListAsync(cancellationToken);

        var byPosition = positionGroups
            .Select(group => new PositionDistribution(
                group.Name,
                group.Count))
            .OrderByDescending(item => item.EmployeesCount)
            .ToList();

        var statusCounts = await employees
            .GroupBy(user => user.Status)
            .Select(group => new
            {
                Status = group.Key,
                Count = group.Count()
            })
            .ToListAsync(cancellationToken);

        var byStatus = Enum.GetValues<EmployeeStatus>()
            .Select(status => new StatusDistribution(
                status,
                statusCounts
                    .FirstOrDefault(item => item.Status == status)
                    ?.Count ?? 0))
            .ToList();

        var firstMonth = new DateOnly(
            DateTime.UtcNow.Year,
            DateTime.UtcNow.Month,
            1).AddMonths(-(MonthsBack - 1));

        var hireDates = await employees
            .Where(user => user.HireDate >= firstMonth)
            .Select(user => user.HireDate!.Value)
            .ToListAsync(cancellationToken);

        var hiresByMonth = Enumerable.Range(0, MonthsBack)
            .Select(offset =>
            {
                var month = firstMonth.AddMonths(offset);

                return new MonthlyHires(
                    month.Year,
                    month.Month,
                    hireDates.Count(date =>
                        date.Year == month.Year
                        && date.Month == month.Month));
            })
            .ToList();

        return new GetStatisticsResponse
        {
            TotalEmployees = totalEmployees,
            ActiveEmployees = activeEmployees,
            TotalDepartments = totalDepartments,
            TotalPositions = totalPositions,
            AverageSalary = averageSalary,
            ActivePayroll = activePayroll,
            ByDepartment = byDepartment,
            ByStatus = byStatus,
            ByPosition = byPosition,
            HiresByMonth = hiresByMonth
        };
    }
}
