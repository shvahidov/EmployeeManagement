using Application.Features.Departments.GetDepartments;
using Application.Features.Departments.UpdateDepartment;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Pages;

namespace Presentation.Pages.Departments;

[Authorize(Roles = UserRoles.Admin)]
public class EditModel : AppPageModel
{
    private readonly IMediator _mediator;

    public EditModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public UpdateDepartmentCommand Department { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetDepartmentsQuery(),
            cancellationToken);

        var department = response.Departments
            .SingleOrDefault(item => item.Id == id);

        if (department is null)
        {
            return NotFound();
        }

        Department = new UpdateDepartmentCommand
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _mediator.Send(Department, cancellationToken);
        }
        catch (ValidationException exception)
        {
            AddValidationErrors(exception, nameof(Department));

            return Page();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToPage("Index");
    }
}
