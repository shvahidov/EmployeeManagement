using Application.Features.Departments.GetDepartments;
using Application.Features.Users.Management.GetColleagues;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Pages.Colleagues;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<ColleagueListItem> Colleagues { get; private set; } = [];

    public SelectList Departments { get; private set; } = null!;

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? DepartmentId { get; set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetColleaguesQuery(SearchTerm, DepartmentId),
            cancellationToken);

        Colleagues = response.Colleagues;

        var departments = await _mediator.Send(
            new GetDepartmentsQuery(),
            cancellationToken);

        Departments = new SelectList(
            departments.Departments,
            "Id",
            "Name",
            DepartmentId);
    }

    public static string StatusLabel(EmployeeStatus status)
    {
        return status switch
        {
            EmployeeStatus.Active => "Работает",
            EmployeeStatus.Vacation => "В отпуске",
            EmployeeStatus.SickLeave => "На больничном",
            EmployeeStatus.Fired => "Уволен",
            _ => status.ToString()
        };
    }
}
