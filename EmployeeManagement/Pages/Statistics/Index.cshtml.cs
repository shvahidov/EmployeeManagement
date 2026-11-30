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

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Statistics = await _mediator.Send(
            new GetStatisticsQuery(
                IncludePayroll: User.IsInRole(UserRoles.Admin)),
            cancellationToken);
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
            : month.ToString();

        return $"{monthName} {year % 100:00}";
    }
}
