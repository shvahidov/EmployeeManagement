using Application.Features.Employees;
using Application.Features.Employees.GetEmployee;
using Application.Services;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Presentation.Pages.Employees;

public class IndexModel : PageModel
{
    private readonly IMediator _mediator;
    private readonly IEmployeeService _employeeService;

    public IndexModel(
        IMediator mediator,
        IEmployeeService employeeService)
    {
        _mediator = mediator;
        _employeeService = employeeService;
    }

    public IList<Domain.Entities.Employee> Employees { get; set; } = [];

    public SelectList Departments { get; set; } = null!;

    public SelectList Positions { get; set; } = null!;

    public List<SelectListItem> Statuses { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? DepartmentId { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? PositionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public EmployeeStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SortOrder { get; set; } = "lastName";

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalPages { get; set; }

    public int TotalEmployees { get; set; }

    public async Task OnGetAsync(
        CancellationToken cancellationToken)
    {
        var request = new GetEmployeesRequest
        {
            SearchTerm = SearchTerm,
            DepartmentId = DepartmentId,
            PositionId = PositionId,
            Status = Status,
            SortOrder = SortOrder,
            PageIndex = PageIndex,
            PageSize = PageSize
        };

        var result = await _mediator.Send(
            request,
            cancellationToken);

        Employees = result.Employees;
        TotalEmployees = result.TotalEmployees;
        TotalPages = result.TotalPages;
        PageIndex = result.PageIndex;

        Departments = new SelectList(
            await _employeeService.GetDepartmentsAsync(
                cancellationToken),
            "Id",
            "Name",
            DepartmentId);

        Positions = new SelectList(
            await _employeeService.GetPositionsAsync(
                cancellationToken),
            "Id",
            "Name",
            PositionId);

        Statuses = Enum.GetValues<EmployeeStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = status.ToString(),
                Selected = Status == status
            })
            .ToList();
    }
}
