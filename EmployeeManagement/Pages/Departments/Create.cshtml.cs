using Domain.Entities;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Domain.Constants;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Pages.Departments;

[Authorize(Roles = UserRoles.Admin)]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public CreateModel(ApplicationDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Department Department { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Department.Id = Guid.NewGuid();

        _context.Departments.Add(Department);
        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
