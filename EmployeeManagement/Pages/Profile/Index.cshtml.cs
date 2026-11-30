using Application.Features.Users.Management.GetProfile;
using Domain.Constants;
using Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Presentation.Pages.Profile;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public GetProfileResponse? Profile { get; private set; }

    public string Email { get; private set; } = string.Empty;

    public string Role { get; private set; } = string.Empty;

    public string DisplayName => Profile is not null
        ? string.Join(
            " ",
            new[]
            {
                Profile.LastName,
                Profile.FirstName,
                Profile.MiddleName
            }.Where(part => !string.IsNullOrWhiteSpace(part)))
        : Email;

    public string RoleLabel => Role switch
    {
        UserRoles.Admin => "Администратор",
        UserRoles.User => "Сотрудник",
        _ => Role
    };

    public string Initials
    {
        get
        {
            if (Profile is not null)
            {
                return string.Concat(
                        Profile.LastName.FirstOrDefault(),
                        Profile.FirstName.FirstOrDefault())
                    .ToUpperInvariant();
            }

            return Email.Length > 0
                ? Email[..1].ToUpperInvariant()
                : "?";
        }
    }

    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        Email = User.Identity?.Name ?? string.Empty;
        Role = User.FindFirst(
            System.Security.Claims.ClaimTypes.Role)?.Value ?? string.Empty;

        if (string.IsNullOrWhiteSpace(Email))
        {
            return;
        }

        Profile = await _mediator.Send(
            new GetProfileQuery(Email),
            cancellationToken);
    }

    public static string StatusLabel(EmployeeStatus status)
    {
        return status switch
        {
            EmployeeStatus.Active => "Работает",
            EmployeeStatus.Vacation => "В отпуске",
            EmployeeStatus.SickLeave => "На больничном",
            EmployeeStatus.Fired => "Уволен",
            _ => status.ToString()
        };
    }
}
