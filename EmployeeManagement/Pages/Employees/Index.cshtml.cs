using Application.Features.Employees;
using Application.Features.Employees.GetEmployee;
using Application.Interfaces;
using Application.Services;
using Domain.Constants;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Pages.Employees;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;
    private readonly IEmployeeService _employeeService;
    private readonly IApplicationDbContext _context;

    public IndexModel(
        IMediator mediator,
        IEmployeeService employeeService,
        IApplicationDbContext context)
    {
        _mediator = mediator;
        _employeeService = employeeService;
        _context = context;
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

    public IReadOnlyDictionary<string, string> AccessRolesByEmail { get; private set; }
        = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    public string? GetAccessRole(string email)
    {
        return AccessRolesByEmail.TryGetValue(email, out var role)
            ? role
            : null;
    }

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

        if (User.IsInRole(UserRoles.Admin) && Employees.Count > 0)
        {
            var employeeEmails = Employees
                .Select(employee => employee.Email.ToLowerInvariant())
                .ToArray();

            var accessRoles = await _context.Users
                .AsNoTracking()
                .Where(user => employeeEmails.Contains(user.Email))
                .Select(user => new { user.Email, user.Role })
                .ToListAsync(cancellationToken);

            AccessRolesByEmail = accessRoles.ToDictionary(
                item => item.Email,
                item => item.Role,
                StringComparer.OrdinalIgnoreCase);
        }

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
