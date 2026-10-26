
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Pages.Employees;

public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IValidator<Employee> _validator;

    public CreateModel(
        ApplicationDbContext context,
        IValidator<Employee> validator)
    {
        _context = context;
        _validator = validator;
    }

    [BindProperty]
    public Employee Employee { get; set; } = new();

    public SelectList Departments { get; set; } = null!;
    public SelectList Positions { get; set; } = null!;

    public List<SelectListItem> Statuses { get; set; } = [];

    private async Task LoadOptionsAsync()
    {
        Departments = new SelectList(
            await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync(),
            "Id",
            "Name",
            Employee.DepartmentId);

        Positions = new SelectList(
            await _context.Positions
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync(),
            "Id",
            "Name",
            Employee.PositionId);

        Statuses = Enum.GetValues<EmployeeStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = status.ToString(),
                Selected = Employee.Status == status
            })
            .ToList();
    }

    public async Task OnGetAsync()
    {
        await LoadOptionsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // 1. Проверяем Employee с помощью FluentValidation.
        var validationResult =
            await _validator.ValidateAsync(Employee);

        // 2. Переносим ошибки валидатора в ModelState.
        foreach (var error in validationResult.Errors)
        {
            ModelState.AddModelError(
                $"Employee.{error.PropertyName}",
                error.ErrorMessage);
        }

        // 3. Если данные некорректны, возвращаем форму.
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        // 4. Сохраняем сотрудника, если проверки пройдены.
        try
        {
            Employee.Id = Guid.NewGuid();

            _context.Employees.Add(Employee);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Не удалось сохранить сотрудника. " +
                "Проверьте данные и попробуйте ещё раз.");

            await LoadOptionsAsync();
            return Page();
        }
    }
}
