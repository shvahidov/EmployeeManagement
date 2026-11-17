using Application.Features.Employees.CreateEmployee;
using Application.Services;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

using Domain.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Pages.Employees;

[Authorize(Roles = UserRoles.Admin)]
public class CreateModel : PageModel
{
    private readonly IMediator _mediator;
    private readonly IEmployeeService _employeeService;

    public CreateModel(
        IMediator mediator,
        IEmployeeService employeeService)
    {
        _mediator = mediator;
        _employeeService = employeeService;
    }

    [BindProperty]
    public CreateEmployeeRequest Employee { get; set; } = new();

    public SelectList Departments { get; set; } = null!;
    public SelectList Positions { get; set; } = null!;

    public List<SelectListItem> Statuses { get; set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadListsAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(
    CancellationToken cancellationToken)
{
    if (!ModelState.IsValid)
    {
        await LoadListsAsync(cancellationToken);
        return Page();
    }

    try
    {
        await _mediator.Send(Employee, cancellationToken);
        return RedirectToPage("./Index");
    }
    catch (ValidationException exception)
    {
        ModelState.AddModelError(
            "Employee.Email",
            exception.Message);

        await LoadListsAsync(cancellationToken);
        return Page();
    }
}
    private async Task LoadListsAsync(
        CancellationToken cancellationToken)
    {
        Departments = new SelectList(
            await _employeeService.GetDepartmentsAsync(cancellationToken),
            "Id",
            "Name",
            Employee.DepartmentId);

        Positions = new SelectList(
            await _employeeService.GetPositionsAsync(cancellationToken),
            "Id",
            "Name",
            Employee.PositionId);

        Statuses = Enum.GetValues<EmployeeStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = status.ToString(),
                Selected = Employee.Status == status
            })
            .ToList();
    }
}
