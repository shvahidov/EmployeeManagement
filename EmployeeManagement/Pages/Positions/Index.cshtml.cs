using Domain.Entities;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Authorization;

namespace Presentation.Pages.Positions;

[Authorize]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Position> Positions { get; private set; }
        = new List<Position>();

    public async Task OnGetAsync()
    {
        Positions = await _context.Positions
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}
