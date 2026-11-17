
using Application.Features.Employees.GetEmployeeById;
using Application.Features.Employees.UpdateEmployee;
using Application.Services;
using AutoMapper;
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
public class EditModel : PageModel
{
    private readonly IMediator _mediator;
    private readonly IEmployeeService _employeeService;
    private readonly IMapper _mapper;

    public EditModel(
        IMediator mediator,
        IEmployeeService employeeService,
        IMapper mapper)
    {
        _mediator = mediator;
        _employeeService = employeeService;
        _mapper = mapper;
    }

    [BindProperty]
    public UpdateEmployeeRequest Employee { get; set; } = new();

    public SelectList Departments { get; set; } = null!;
    public SelectList Positions { get; set; } = null!;
    public List<SelectListItem> Statuses { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var employee = await _mediator.Send(
            new GetEmployeeByIdRequest { Id = id },
            cancellationToken);

        if (employee is null)
            return NotFound();

        Employee = _mapper.Map<UpdateEmployeeRequest>(employee);

        await LoadOptionsAsync(cancellationToken);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(cancellationToken);
            return Page();
        }

        try
        {
            await _mediator.Send(Employee, cancellationToken);

            return RedirectToPage("./Index");
        }
        catch (ValidationException exception)
        {
            foreach (var error in exception.Errors)
            {
                ModelState.AddModelError(
                    $"Employee.{error.PropertyName}",
                    error.ErrorMessage);
            }

            await LoadOptionsAsync(cancellationToken);
            return Page();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    private async Task LoadOptionsAsync(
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
