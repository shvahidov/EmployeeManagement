using Application.Features.Users.Management.DeleteUser;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EmployeeManagement.Pages.Admin.Users;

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
                new DeleteUserRequest { Id = id },
                cancellationToken);

            if (!deleted)
            {
                return NotFound();
            }
        }
        catch (InvalidOperationException exception)
        {
            TempData["Error"] = exception.Message;
        }

        return RedirectToPage("./Index");
    }
}
