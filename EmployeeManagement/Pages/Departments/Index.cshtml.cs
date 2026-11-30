using Application.Features.Departments.GetDepartments;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages.Departments;

[Authorize(Roles = UserRoles.Admin)]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<DepartmentListItem> Departments { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetDepartmentsQuery(),
            cancellationToken);

        Departments = response.Departments;
    }
}
