using Domain.Entities;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Domain.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Pages.Positions;

[Authorize(Roles = UserRoles.Admin)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Position Position { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Position.Id = Guid.NewGuid();

        _context.Positions.Add(Position);
        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
