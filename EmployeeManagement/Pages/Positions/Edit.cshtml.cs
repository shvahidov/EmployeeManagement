using Application.Features.Positions.GetPositions;
using Application.Features.Positions.UpdatePosition;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages.Positions;

[Authorize(Roles = UserRoles.Admin)]
public class EditModel : PageModel
{
    private readonly IMediator _mediator;

    public EditModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public UpdatePositionCommand Position { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetPositionsQuery(),
            cancellationToken);

        var position = response.Positions
            .SingleOrDefault(item => item.Id == id);

        if (position is null)
        {
            return NotFound();
        }

        Position = new UpdatePositionCommand
        {
            Id = position.Id,
            Name = position.Name,
            Description = position.Description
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
            await _mediator.Send(Position, cancellationToken);
        }
        catch (ValidationException exception)
        {
            foreach (var error in exception.Errors)
            {
                ModelState.AddModelError(
                    $"Position.{error.PropertyName}",
                    error.ErrorMessage);
            }

            return Page();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        return RedirectToPage("Index");
    }
}
