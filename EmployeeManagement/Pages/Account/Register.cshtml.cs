using Microsoft.AspNetCore.Mvc.RazorPages;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Application.Features.Auth.Register;
using Domain.Constants;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EmployeeManagement.Pages.Account;

[AllowAnonymous]
[EnableRateLimiting("auth")]
public class Register : PageModel
{
    private readonly IMediator _mediator;

    public Register(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public IActionResult OnGet()
    {
        return User.Identity?.IsAuthenticated == true
            ? RedirectToLocalPage()
            : Page();
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (Input.Password != Input.ConfirmPassword)
        {
            ModelState.AddModelError(
                "Input.ConfirmPassword",
                "Пароли не совпадают.");
            return Page();
        }

        RegisterResult result;

        try
        {
            result = await _mediator.Send(
                new RegisterCommand(
                    Input.Email,
                    Input.Password,
                    Input.LastName,
                    Input.FirstName,
                    Input.MiddleName,
                    Input.Phone,
                    Input.BirthDate!.Value),
                cancellationToken);
        }
        catch (FluentValidation.ValidationException exception)
        {
            AddValidationErrors(exception);
            return Page();
        }
        catch (InvalidOperationException)
        {
            ModelState.AddModelError(
                "Input.Email",
                "Пользователь с таким email уже существует.");
            return Page();
        }

        var email = Input.Email.Trim().ToLowerInvariant();
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, result.Id.ToString()),
            new Claim(ClaimTypes.Name, email),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, result.Role)
        };

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme));

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return RedirectToLocalPage();
    }

    private IActionResult RedirectToLocalPage()
    {
        return Url.IsLocalUrl(ReturnUrl)
            ? LocalRedirect(ReturnUrl!)
            : RedirectToPage("/Index");
    }

    private void AddValidationErrors(FluentValidation.ValidationException exception)
    {
        foreach (var error in exception.Errors)
        {
            ModelState.AddModelError(string.Empty, error.ErrorMessage);
        }
    }

    public class InputModel
    {
        [Required(ErrorMessage = "Укажите email.")]
        [EmailAddress(ErrorMessage = "Укажите корректный email.")]
        [StringLength(256)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите пароль.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "Пароль должен содержать от 8 до 100 символов.")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Повторите пароль.")]
        [DataType(DataType.Password)]
        [StringLength(100)]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите фамилию.")]
        [StringLength(100, ErrorMessage = "Фамилия не должна превышать 100 символов.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите имя.")]
        [StringLength(100, ErrorMessage = "Имя не должно превышать 100 символов.")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Отчество не должно превышать 100 символов.")]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Укажите телефон.")]
        [StringLength(30, ErrorMessage = "Телефон не должен превышать 30 символов.")]
        [RegularExpression(@"^\+?[0-9\s()\-]+$", ErrorMessage = "Укажите корректный номер телефона.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите дату рождения.")]
        [DataType(DataType.Date)]
        public DateOnly? BirthDate { get; set; }
    }
}
