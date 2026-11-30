using Application.Interfaces;
using Domain.Constants;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.CreateUser;

public class CreateUserRequestValidator
    : AbstractValidator<CreateUserRequest>
{
    public CreateUserRequestValidator(IApplicationDbContext context)
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Введите email.")
            .EmailAddress().WithMessage("Введите корректный email.")
            .MaximumLength(256)
            .WithMessage("Email не должен превышать 256 символов.")
            .MustAsync(async (email, cancellationToken) =>
            {
                var normalizedEmail = email.Trim().ToLowerInvariant();

                return !await context.Users.AnyAsync(
                    user => user.Email == normalizedEmail,
                    cancellationToken);
            })
            .WithMessage("Пользователь с таким email уже существует.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Введите пароль.")
            .MinimumLength(8).WithMessage("Пароль должен содержать минимум 8 символов.")
            .MaximumLength(100)
            .WithMessage("Пароль не должен превышать 100 символов.")
            .Must(password => password.Any(char.IsLetter)
                              && password.Any(char.IsDigit))
            .WithMessage("Пароль должен содержать буквы и цифры.");

        RuleFor(x => x.Role)
            .Must(UserRoles.IsValid)
            .WithMessage("Выбрана неизвестная роль.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Введите имя.")
            .MaximumLength(100).WithMessage("Имя не должно превышать 100 символов.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Введите фамилию.")
            .MaximumLength(100).WithMessage("Фамилия не должна превышать 100 символов.");

        RuleFor(x => x.MiddleName)
            .MaximumLength(100).WithMessage("Отчество не должно превышать 100 символов.");

        RuleFor(x => x.Phone)
            .MaximumLength(30).WithMessage("Телефон не должен превышать 30 символов.")
            .Matches(@"^\+?[0-9\s()\-]+$")
            .When(x => !string.IsNullOrWhiteSpace(x.Phone))
            .WithMessage("Введите корректный номер телефона.");

        RuleFor(x => x.BirthDate)
            .LessThan(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Дата рождения должна быть в прошлом.");

        RuleFor(x => x.HireDate)
            .LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Дата приёма не может быть в будущем.");

        RuleFor(x => x.Salary)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Зарплата не может быть отрицательной.");

        RuleFor(x => x.DepartmentId)
            .NotEmpty().WithMessage("Выберите отдел.")
            .MustAsync(async (id, cancellationToken) =>
                await context.Departments.AnyAsync(
                    department => department.Id == id,
                    cancellationToken))
            .WithMessage("Выбранный отдел не существует.");

        RuleFor(x => x.PositionId)
            .NotEmpty().WithMessage("Выберите должность.")
            .MustAsync(async (id, cancellationToken) =>
                await context.Positions.AnyAsync(
                    position => position.Id == id,
                    cancellationToken))
            .WithMessage("Выбранная должность не существует.");
    }
}
