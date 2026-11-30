using Application.Features.Departments.GetDepartments;
using Application.Features.Positions.GetPositions;
using Application.Features.Users.Management.GetUserById;
using Application.Features.Users.Management.UpdateUser;
using AutoMapper;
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
public class EditModel : PageModel
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public EditModel(
        IMediator mediator,
        IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [BindProperty]
    public new UpdateUserRequest User { get; set; } = new();

    public string Role { get; private set; } = UserRoles.User;

    public SelectList Departments { get; private set; } = null!;

    public SelectList Positions { get; private set; } = null!;

    public List<SelectListItem> Statuses { get; private set; } = [];

    public async Task<IActionResult> OnGetAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(
            new GetUserByIdRequest { Id = id },
            cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        User = _mapper.Map<UpdateUserRequest>(user);

        if (user.BirthDate is null)
        {
            User.BirthDate = DateOnly.FromDateTime(
                DateTime.Today.AddYears(-18));
        }

        if (user.HireDate is null)
        {
            User.HireDate = DateOnly.FromDateTime(DateTime.Today);
        }

        Role = user.Role;

        await LoadOptionsAsync(cancellationToken);

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadOptionsAsync(cancellationToken);
            return Page();
        }

        try
        {
            await _mediator.Send(User, cancellationToken);
        }
        catch (ValidationException exception)
        {
            AddErrors(exception);
            await LoadOptionsAsync(cancellationToken);
            return Page();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }

        TempData["Success"] = "Данные сотрудника обновлены.";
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

    private async Task LoadOptionsAsync(
        CancellationToken cancellationToken)
    {
        var user = await _mediator.Send(
            new GetUserByIdRequest { Id = User.Id },
            cancellationToken);

        Role = user?.Role ?? Role;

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
    }
}
