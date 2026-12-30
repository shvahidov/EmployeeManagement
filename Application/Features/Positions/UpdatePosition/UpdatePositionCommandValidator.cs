using Application.Interfaces;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Positions.UpdatePosition;

public class UpdatePositionCommandValidator
    : AbstractValidator<UpdatePositionCommand>
{
    private readonly IApplicationDbContext _context;

    public UpdatePositionCommandValidator(IApplicationDbContext context)
    {
        _context = context;

        RuleFor(command => command.Id)
            .NotEmpty().WithMessage("Не указана должность.");

        RuleFor(command => command.Name)
            .NotEmpty().WithMessage("Введите название должности.")
            .MaximumLength(100)
            .WithMessage("Название не должно превышать 100 символов.");

        RuleFor(command => command.Description)
            .MaximumLength(500)
            .WithMessage("Описание не должно превышать 500 символов.");

        RuleFor(command => command.Name)
            .MustAsync(BeUniqueNameAsync)
            .WithMessage("Должность с таким названием уже существует.")
            .When(command => !string.IsNullOrWhiteSpace(command.Name));
    }

    private async Task<bool> BeUniqueNameAsync(
        UpdatePositionCommand command,
        string name,
        CancellationToken cancellationToken)
    {
        var normalizedName = name.Trim();

        return !await _context.Positions.AnyAsync(
            position => position.Id != command.Id
                        && position.Name.Equals(
                            normalizedName,
                            System.StringComparison.OrdinalIgnoreCase),
            cancellationToken);
    }
}
