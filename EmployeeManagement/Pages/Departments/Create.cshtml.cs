using Application.Features.Departments.CreateDepartment;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Pages;

namespace Presentation.Pages.Departments;

[Authorize(Roles = UserRoles.Admin)]
public class CreateModel : AppPageModel
{
    private readonly IMediator _mediator;

    public CreateModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public CreateDepartmentCommand Department { get; set; } = new();

    public void OnGet()
    {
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

        return RedirectToPage("Index");
    }
}
