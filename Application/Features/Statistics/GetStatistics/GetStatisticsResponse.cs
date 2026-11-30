using Domain.Enums;

namespace Application.Features.Statistics.GetStatistics;

public sealed record DepartmentDistribution(
    string DepartmentName,
    int EmployeesCount);

public sealed record StatusDistribution(
    EmployeeStatus Status,
    int EmployeesCount);

public sealed record MonthlyHires(
    int Year,
    int Month,
    int Hires);

public sealed record PositionDistribution(
    string PositionName,
    int EmployeesCount);

public sealed class GetStatisticsResponse
{
    public int TotalEmployees { get; init; }

    public int ActiveEmployees { get; init; }

    public int TotalDepartments { get; init; }

    public int TotalPositions { get; init; }

    public decimal AverageSalary { get; init; }

    public decimal? ActivePayroll { get; init; }

    public IReadOnlyList<DepartmentDistribution> ByDepartment { get; init; } = [];

    public IReadOnlyList<StatusDistribution> ByStatus { get; init; } = [];

    public IReadOnlyList<PositionDistribution> ByPosition { get; init; } = [];

    public IReadOnlyList<MonthlyHires> HiresByMonth { get; init; } = [];
}
