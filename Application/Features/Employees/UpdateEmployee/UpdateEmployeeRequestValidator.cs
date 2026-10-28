using Application.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Employees.UpdateEmployee;

public class UpdateEmployeeRequestValidator
    : AbstractValidator<UpdateEmployeeRequest>
{
    public UpdateEmployeeRequestValidator(IApplicationDbContext context)
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Введите имя.")
            .MaximumLength(100)
            .WithMessage("Имя не должно превышать 100 символов.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Введите фамилию.")
            .MaximumLength(100)
            .WithMessage("Фамилия не должна превышать 100 символов.");

        RuleFor(x => x.MiddleName)
            .MaximumLength(100)
            .WithMessage("Отчество не должно превышать 100 символов.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Введите email.")
            .EmailAddress().WithMessage("Введите корректный email.")
            .MustAsync(async (request, email, cancellationToken) =>
                !await context.Employees.AnyAsync(
                    e => e.Email == email && e.Id != request.Id,
                    cancellationToken))
            .WithMessage("Сотрудник с таким email уже существует.");

        RuleFor(x => x.Phone)
            .MaximumLength(30)
            .WithMessage("Телефон не должен превышать 30 символов.");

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
                    d => d.Id == id,
                    cancellationToken))
            .WithMessage("Выбранный отдел не существует.");

        RuleFor(x => x.PositionId)
            .NotEmpty().WithMessage("Выберите должность.")
            .MustAsync(async (id, cancellationToken) =>
                await context.Positions.AnyAsync(
                    p => p.Id == id,
                    cancellationToken))
            .WithMessage("Выбранная должность не существует.");
    }
}