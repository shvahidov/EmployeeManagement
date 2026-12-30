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

    public SelectList Departments { get; private set; } =
        new(Array.Empty<object>(), "Id", "Name");

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? DepartmentId { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool OnlyActive { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; } = 12;

    public int TotalColleagues { get; private set; }

    public int TotalPages { get; private set; }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetColleaguesQuery(
                SearchTerm,
                DepartmentId,
                OnlyActive,
                PageIndex,
                PageSize),
            cancellationToken);

        Colleagues = response.Colleagues;
        TotalColleagues = response.TotalColleagues;
        TotalPages = response.TotalPages;
        PageIndex = response.PageIndex;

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
