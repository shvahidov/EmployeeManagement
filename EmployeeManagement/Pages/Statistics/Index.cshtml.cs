using System.Globalization;
using System.Text.Json;
using Application.Features.Statistics.GetStatistics;
using Domain.Constants;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages.Statistics;

[Authorize(Roles = UserRoles.Admin)]
public class IndexModel : PageModel
{
    private static readonly string[] MonthNames =
    [
        "янв", "фев", "мар", "апр", "май", "июн",
        "июл", "авг", "сен", "окт", "ноя", "дек"
    ];

    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public GetStatisticsResponse Statistics { get; private set; } = new();

    public IReadOnlyList<PositionDistribution> TopPositions { get; private set; } = [];

    public int FiredCount { get; private set; }

    public string ChartDataJson { get; private set; } = "{}";

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Statistics = await _mediator.Send(
            new GetStatisticsQuery(
                IncludePayroll: User.IsInRole(UserRoles.Admin)),
            cancellationToken);

        TopPositions = Statistics.ByPosition.Take(8).ToList();
        FiredCount = Statistics.ByStatus
            .Where(item => item.Status == EmployeeStatus.Fired)
            .Select(item => item.EmployeesCount)
            .FirstOrDefault();

        ChartDataJson = JsonSerializer.Serialize(new
        {
            departmentLabels = Statistics.ByDepartment
                .Select(item => item.DepartmentName),
            departmentValues = Statistics.ByDepartment
                .Select(item => item.EmployeesCount),
            statusLabels = Statistics.ByStatus
                .Select(item => StatusLabel(item.Status)),
            statusValues = Statistics.ByStatus
                .Select(item => item.EmployeesCount),
            monthLabels = Statistics.HiresByMonth
                .Select(item => MonthLabel(item.Year, item.Month)),
            hiresValues = Statistics.HiresByMonth
                .Select(item => item.Hires),
            positionLabels = TopPositions
                .Select(item => item.PositionName),
            positionValues = TopPositions
                .Select(item => item.EmployeesCount)
        });
    }

    public static string StatusLabel(EmployeeStatus status)
    {
        return status switch
        {
            EmployeeStatus.Active => "Работают",
            EmployeeStatus.Vacation => "В отпуске",
            EmployeeStatus.SickLeave => "На больничном",
            EmployeeStatus.Fired => "Уволены",
            _ => status.ToString()
        };
    }

    public static string MonthLabel(int year, int month)
    {
        var monthName = month is >= 1 and <= 12
            ? MonthNames[month - 1]
            : month.ToString(CultureInfo.InvariantCulture);

        return $"{monthName} {year % 100:00}";
    }
}
