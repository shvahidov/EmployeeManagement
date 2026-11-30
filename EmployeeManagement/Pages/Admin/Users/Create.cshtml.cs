using Application.Features.Departments.GetDepartments;
using Application.Features.Positions.GetPositions;
using Application.Features.Users.Management.CreateUser;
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
public class CreateModel : PageModel
{
    private readonly IMediator _mediator;

    public CreateModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public new CreateUserRequest User { get; set; } = new();

    public SelectList Departments { get; private set; } = null!;

    public SelectList Positions { get; private set; } = null!;

    public List<SelectListItem> Statuses { get; private set; } = [];

    public List<SelectListItem> Roles { get; private set; } = [];

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        User.Status = EmployeeStatus.Active;
        User.Role = UserRoles.User;

        await LoadListsAsync(cancellationToken);
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadListsAsync(cancellationToken);
            return Page();
        }

        try
        {
            await _mediator.Send(User, cancellationToken);
        }
        catch (ValidationException exception)
        {
            AddErrors(exception);
            await LoadListsAsync(cancellationToken);
            return Page();
        }
        catch (InvalidOperationException exception)
        {
            ModelState.AddModelError("User.Email", exception.Message);
            await LoadListsAsync(cancellationToken);
            return Page();
        }

        TempData["Success"] = "Сотрудник добавлен. Он может войти с указанным email и паролем.";
        return RedirectToPage("./Index");
    }

    private void AddErrors(ValidationException exception)
    {
        foreach (var error in exception.Errors)
        {
            ModelState.AddModelError(
                $"User.{error.PropertyName}",
                error.ErrorMessage);
        }
    }

    private async Task LoadListsAsync(
        CancellationToken cancellationToken)
    {
        var departments = await _mediator.Send(
            new GetDepartmentsQuery(),
            cancellationToken);

        Departments = new SelectList(
            departments.Departments,
            "Id",
            "Name",
            User.DepartmentId);

        var positions = await _mediator.Send(
            new GetPositionsQuery(),
            cancellationToken);

        Positions = new SelectList(
            positions.Positions,
            "Id",
            "Name",
            User.PositionId);

        Statuses = Enum.GetValues<EmployeeStatus>()
            .Select(status => new SelectListItem
            {
                Value = status.ToString(),
                Text = IndexModel.StatusLabel(status),
                Selected = User.Status == status
            })
            .ToList();

        Roles = Domain.Constants.UserRoles.All
            .Select(role => new SelectListItem
            {
                Value = role,
                Text = IndexModel.RoleLabel(role),
                Selected = User.Role == role
            })
            .ToList();
    }
}
