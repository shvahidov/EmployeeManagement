using FluentValidation;

namespace Application.Features.Auth.Register;

public class RegisterCommandValidator
    : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress()
            .MaximumLength(256);

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(100)
            .Must(password => password.Any(char.IsLetter)
                              && password.Any(char.IsDigit))
            .WithMessage("Пароль должен содержать буквы и цифры.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Введите фамилию.")
            .MaximumLength(100).WithMessage("Фамилия не должна превышать 100 символов.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Введите имя.")
            .MaximumLength(100).WithMessage("Имя не должно превышать 100 символов.");

        RuleFor(x => x.MiddleName)
            .MaximumLength(100).WithMessage("Отчество не должно превышать 100 символов.");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Введите телефон.")
            .MaximumLength(30).WithMessage("Телефон не должен превышать 30 символов.")
            .Matches(@"^\+?[0-9\s()\-]+$")
            .WithMessage("Введите корректный номер телефона.");

        RuleFor(x => x.BirthDate)
            .LessThan(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Дата рождения должна быть в прошлом.");
    }
}
