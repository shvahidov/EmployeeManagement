using Application.Features.Positions.DeletePosition;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages.Positions;

[Authorize(Roles = UserRoles.Admin)]
public class DeleteModel : PageModel
{
    private readonly IMediator _mediator;

    public DeleteModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IActionResult> OnPostDeleteAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _mediator.Send(
                new DeletePositionCommand(id),
                cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }
        }
        catch (ValidationException exception)
        {
            TempData["Error"] = string.Join(
                " ",
                exception.Errors.Select(error => error.ErrorMessage));
        }

        return RedirectToPage("Index");
    }
}
