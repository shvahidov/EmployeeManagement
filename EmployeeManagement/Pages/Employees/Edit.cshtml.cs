
using Domain.Entities;
using Domain.Enums;
using FluentValidation;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Pages.Employees;

public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IValidator<Employee> _validator;

    public EditModel(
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

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var employee = await _context.Employees
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
            return NotFound();

        Employee = employee;

        await LoadOptionsAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // Навигационные свойства не отправляются HTML-формой.
        ModelState.Remove("Employee.Department");
        ModelState.Remove("Employee.Position");

        // Проверяем, что редактируемый сотрудник существует.
        var existingEmployee = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == Employee.Id);

        if (existingEmployee == null)
            return NotFound();

        // Проверяем данные с помощью FluentValidation.
        var validationResult =
            await _validator.ValidateAsync(Employee);

        foreach (var error in validationResult.Errors)
        {
            ModelState.AddModelError(
                $"Employee.{error.PropertyName}",
                error.ErrorMessage);
        }

        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync();
            return Page();
        }

        // Обновляем только разрешённые поля.
        existingEmployee.FirstName = Employee.FirstName;
        existingEmployee.LastName = Employee.LastName;
        existingEmployee.MiddleName = Employee.MiddleName;
        existingEmployee.Email = Employee.Email.Trim();
        existingEmployee.Phone = Employee.Phone;
        existingEmployee.BirthDate = Employee.BirthDate;
        existingEmployee.HireDate = Employee.HireDate;
        existingEmployee.Salary = Employee.Salary;
        existingEmployee.Status = Employee.Status;
        existingEmployee.DepartmentId = Employee.DepartmentId;
        existingEmployee.PositionId = Employee.PositionId;

        try
        {
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
        catch (DbUpdateException)
        {
            // Например, Email уже занят другим сотрудником.
            ModelState.AddModelError(
                "Employee.Email",
                "Не удалось сохранить изменения. " +
                "Возможно, такой Email уже используется.");

            await LoadOptionsAsync();
            return Page();
        }
    }
}
