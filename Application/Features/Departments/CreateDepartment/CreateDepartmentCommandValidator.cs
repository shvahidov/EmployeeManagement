using Application.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Departments.CreateDepartment;

public class CreateDepartmentCommandValidator
    : AbstractValidator<CreateDepartmentCommand>
{
    private readonly IApplicationDbContext _context;

    public CreateDepartmentCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(command => command.Name)
            .NotEmpty().WithMessage("Введите название отдела.")
            .MaximumLength(100)
            .WithMessage("Название не должно превышать 100 символов.");

        RuleFor(command => command.Description)
            .MaximumLength(500)
            .WithMessage("Описание не должно превышать 500 символов.");

        RuleFor(command => command.Name)
            .MustAsync(BeUniqueNameAsync)
            .WithMessage("Отдел с таким названием уже существует.")
            .When(command => !string.IsNullOrWhiteSpace(command.Name));
    }

    private async Task<bool> BeUniqueNameAsync(
        string name,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim();

        return !await _context.Departments.AnyAsync(
            department => department.Name.Equals(
                normalizedName,
                System.StringComparison.OrdinalIgnoreCase),
            cancellationToken);
    }
}
