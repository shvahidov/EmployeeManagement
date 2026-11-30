using Application.Features.Positions.GetPositions;
using Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages.Positions;

[Authorize(Roles = UserRoles.Admin)]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<PositionListItem> Positions { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(
            new GetPositionsQuery(),
            cancellationToken);

        Positions = response.Positions;
    }
}
