using Application.Features.Positions.CreatePosition;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Pages;

namespace Presentation.Pages.Positions;

[Authorize(Roles = UserRoles.Admin)]
public class CreateModel : AppPageModel
{
    private readonly IMediator _mediator;

    public CreateModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public CreatePositionCommand Position { get; set; } = new();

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
            await _mediator.Send(Position, cancellationToken);
        }
        catch (ValidationException exception)
        {
            AddValidationErrors(exception, nameof(Position));

            return Page();
        }

        return RedirectToPage("Index");
    }
}
