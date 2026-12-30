using System.Security.Claims;
using Application.Features.Auth.Users;
using Application.Features.Departments.GetDepartments;
using Application.Features.Positions.GetPositions;
using Application.Features.Users.Management.GetUsers;
using Domain.Constants;
using Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagement.Pages.Admin.Users;

[Authorize(Roles = UserRoles.Admin)]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IReadOnlyList<ManagedUserListItem> Users { get; private set; } = [];

    public SelectList Departments { get; private set; } =
        new(Array.Empty<object>(), "Id", "Name");

    public SelectList Positions { get; private set; } =
        new(Array.Empty<object>(), "Id", "Name");

    public List<SelectListItem> Statuses { get; private set; } = [];

    public List<SelectListItem> Roles { get; private set; } = [];

    [BindProperty(SupportsGet = true)]
    public string? SearchTerm { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? DepartmentId { get; set; }

    [BindProperty(SupportsGet = true)]
    public Guid? PositionId { get; set; }

    [BindProperty(SupportsGet = true)]
    public EmployeeStatus? Status { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? SortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public int TotalPages { get; private set; }

    public int TotalUsers { get; private set; }

    [BindProperty]
    public RoleChangeInput RoleChange { get; set; } = new();

    public string? CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier);

    public bool IsCurrentUser(Guid userId)
    {
        return string.Equals(
            CurrentUserId,
            userId.ToString(),
            StringComparison.OrdinalIgnoreCase);
    }

    public static string StatusLabel(EmployeeStatus? status)
    {
        return status switch
        {
            EmployeeStatus.Active => "Работает",
            EmployeeStatus.Vacation => "В отпуске",
            EmployeeStatus.SickLeave => "На больничном",
            EmployeeStatus.Fired => "Уволен",
            _ => "Не указан"
        };
    }

    public static string DisplayName(ManagedUserListItem user)
    {
        if (!user.HasEmployeeProfile)
        {
            return "Без карточки";
        }

        return string.Join(
            " ",
            new[] { user.LastName, user.FirstName, user.MiddleName }
                .Where(part => !string.IsNullOrWhiteSpace(part)));
    }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        await LoadUsersAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostChangeRoleAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadUsersAsync(cancellationToken);
            return Page();
        }

        if (IsCurrentUser(RoleChange.UserId))
        {
            ModelState.AddModelError(
                string.Empty,
                "Нельзя изменить собственную роль в текущей сессии.");
            await LoadUsersAsync(cancellationToken);
            return Page();
        }

        try
        {
            await _mediator.Send(
                new ChangeUserRoleCommand(
                    RoleChange.UserId,
                    RoleChange.Role),
                cancellationToken);
        }
        catch (ValidationException exception)
        {
            AddErrors(exception.Errors.Select(error => error.ErrorMessage));
            await LoadUsersAsync(cancellationToken);
            return Page();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            await LoadUsersAsync(cancellationToken);
            return Page();
        }
        catch (KeyNotFoundException)
        {
            ModelState.AddModelError(
                string.Empty,
                "Пользователь уже удалён или не существует.");
            await LoadUsersAsync(cancellationToken);
            return Page();
        }

        TempData["Success"] = "Роль пользователя обновлена.";
        return RedirectToPage(new
        {
            SearchTerm,
            DepartmentId,
            PositionId,
            Status,
            SortOrder,
            PageIndex
        });
    }

    private async Task LoadUsersAsync(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetUsersQuery
            {
                SearchTerm = SearchTerm,
                DepartmentId = DepartmentId,
                PositionId = PositionId,
                Status = Status,
                SortOrder = SortOrder ?? "lastName",
                PageIndex = PageIndex,
                PageSize = PageSize
            },
            cancellationToken);

        Users = result.Users;
        TotalUsers = result.TotalUsers;
        TotalPages = result.TotalPages;
        PageIndex = result.PageIndex;

        var departments = await _mediator.Send(
            new GetDepartmentsQuery(),
            cancellationToken);

        Departments = new SelectList(
            departments.Departments,
            "Id",
            "Name",
            DepartmentId);

        var positions = await _mediator.Send(
            new GetPositionsQuery(),
            cancellationToken);

        Positions = new SelectList(
            positions.Positions,
            "Id",
            "Name",
            PositionId);

        Statuses = Enum.GetValues<EmployeeStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = StatusLabel(status),
                Selected = Status == status
            })
            .ToList();

        Roles = Domain.Constants.UserRoles.All
            .Select(role => new SelectListItem
            {
                Value = role,
                Text = RoleLabel(role)
            })
            .ToList();
    }

    public static string RoleLabel(string role)
    {
        return role switch
        {
            UserRoles.Admin => "Администратор",
            UserRoles.User => "Сотрудник",
            _ => role
        };
    }

    private void AddErrors(IEnumerable<string> errors)
    {
        foreach (var error in errors)
        {
            ModelState.AddModelError(string.Empty, error);
        }
    }

    public class RoleChangeInput
    {
        public Guid UserId { get; set; }

        public string Role { get; set; } = UserRoles.User;
    }
}
