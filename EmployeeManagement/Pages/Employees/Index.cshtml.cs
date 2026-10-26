using Domain.Entities;
using Domain.Enums;
using Infrastructure.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Presentation.Pages.Employees;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public IList<Employee> Employees { get; set; } = [];

    public SelectList Departments { get; set; } = null!;
    public SelectList Positions { get; set; } = null!;
    public List<SelectListItem> Statuses { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? DepartmentId { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? PositionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public EmployeeStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SortOrder { get; set; } = "lastName";

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;
    public int TotalPages { get; set; }
    public int TotalEmployees { get; set; }

    public async Task OnGetAsync()
    {
        var query = _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .Include(e => e.Position)
            .AsQueryable();

        // Поиск по имени, фамилии и email
        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            var term = SearchTerm.Trim();

            query = query.Where(e =>
                e.FirstName.Contains(term) ||
                e.LastName.Contains(term) ||
                e.Email.Contains(term));
        }

        // Фильтр по отделу
        if (DepartmentId.HasValue)
        {
            query = query.Where(e =>
                e.DepartmentId == DepartmentId.Value);
        }

        // Фильтр по должности
        if (PositionId.HasValue)
        {
            query = query.Where(e =>
                e.PositionId == PositionId.Value);
        }

        // Фильтр по статусу
        if (Status.HasValue)
        {
            query = query.Where(e =>
                e.Status == Status.Value);
        }

        // Сортировка
        query = SortOrder switch
        {
            "lastName_desc" => query
                .OrderByDescending(e => e.LastName)
                .ThenBy(e => e.FirstName),

            "firstName" => query
                .OrderBy(e => e.FirstName)
                .ThenBy(e => e.LastName),

            "firstName_desc" => query
                .OrderByDescending(e => e.FirstName)
                .ThenBy(e => e.LastName),

            "email" => query.OrderBy(e => e.Email),

            "email_desc" => query.OrderByDescending(e => e.Email),

            "department" => query
                .OrderBy(e => e.Department!.Name)
                .ThenBy(e => e.LastName),

            "position" => query
                .OrderBy(e => e.Position!.Name)
                .ThenBy(e => e.LastName),

            _ => query
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
        };

        // Считаем общее количество после применения фильтров
        TotalEmployees = await query.CountAsync();

        TotalPages = (int)Math.Ceiling(
            TotalEmployees / (double)PageSize);

        // Проверяем номер страницы
        if (PageIndex < 1)
        {
            PageIndex = 1;
        }

        if (TotalPages > 0 && PageIndex > TotalPages)
        {
            PageIndex = TotalPages;
        }

        // Загружаем только записи текущей страницы
        Employees = await query
            .Skip((PageIndex - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        // Заполняем списки фильтров
        Departments = new SelectList(
            await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync(),
            "Id",
            "Name",
            DepartmentId);

        Positions = new SelectList(
            await _context.Positions
                .AsNoTracking()
                .OrderBy(p => p.Name)
                .ToListAsync(),
            "Id",
            "Name",
            PositionId);

        Statuses = Enum.GetValues<EmployeeStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = status.ToString(),
                Selected = Status == status
            })
            .ToList();
    }
}