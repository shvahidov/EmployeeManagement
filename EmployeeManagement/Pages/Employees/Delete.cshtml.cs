using Application.Features.Employees.DeleteEmployee;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Domain.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Pages.Employees;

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
        var deleted = await _mediator.Send(
            new DeleteEmployeeRequest { Id = id },
            cancellationToken);

        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }
}
