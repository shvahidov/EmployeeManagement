using Application.Interfaces;
using Domain.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Validators;

public class EmployeeValidator : AbstractValidator<Employee>
{
    public EmployeeValidator(IApplicationDbContext context)
    {
        RuleFor(e => e.FirstName)
            .NotEmpty()
            .WithMessage("Введите имя")
            .MaximumLength(100)
            .WithMessage("Имя не должно превышать 100 символов");

        RuleFor(e => e.LastName)
            .NotEmpty()
            .WithMessage("Введите фамилию")
            .MaximumLength(100)
            .WithMessage("Фамилия не должна превышать 100 символов");

        RuleFor(e => e.Email)
            .NotEmpty()
            .WithMessage("Введите Email")
            .EmailAddress()
            .WithMessage("Введите корректный Email")
            .MustAsync(async (employee, email, cancellationToken) =>
            {
                if (string.IsNullOrWhiteSpace(email))
                    return true;

                var normalizedEmail = email.Trim().ToLower();

                return !await context.Employees.AnyAsync(
                    e => e.Email.ToLower() == normalizedEmail
                         && e.Id != employee.Id,
                    cancellationToken);
            })
            .WithMessage("Сотрудник с таким Email уже существует");

        RuleFor(e => e.Phone)
            .MaximumLength(30)
            .WithMessage("Номер телефона слишком длинный")
            .Matches(@"^\+?[0-9\s()\-]+$")
            .When(e => !string.IsNullOrWhiteSpace(e.Phone))
            .WithMessage("Введите корректный номер телефона");

        RuleFor(e => e.BirthDate)
            .Must(date => date != default &&
                          date <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Укажите корректную дату рождения");

        RuleFor(e => e.HireDate)
            .Must(date => date != default &&
                          date <= DateOnly.FromDateTime(DateTime.Today))
            .WithMessage("Укажите корректную дату приёма на работу");

        RuleFor(e => e.Salary)
            .GreaterThan(0)
            .WithMessage("Зарплата должна быть больше нуля");

        RuleFor(e => e.DepartmentId)
            .NotEmpty()
            .WithMessage("Выберите отдел");

        RuleFor(e => e.PositionId)
            .NotEmpty()
            .WithMessage("Выберите должность");
    }
}