namespace Domain.Entities;

using Domain.Constants;
using Domain.Enums;

public class User
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public int FailedLoginAttempts { get; set; }

    public DateTimeOffset? LockoutEndUtc { get; set; }

    public string Role { get; set; } = UserRoles.User;

    // Карточка сотрудника. У самостоятельно зарегистрированных
    // пользователей может быть не заполнена.
    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? MiddleName { get; set; }

    public string? Phone { get; set; }

    public DateOnly? BirthDate { get; set; }

    public DateOnly? HireDate { get; set; }

    public decimal? Salary { get; set; }

    public EmployeeStatus? Status { get; set; }

    public Guid? DepartmentId { get; set; }

    public Guid? PositionId { get; set; }

    public Department? Department { get; set; }

    public Position? Position { get; set; }

    public bool HasEmployeeProfile =>
        !string.IsNullOrWhiteSpace(FirstName)
        && !string.IsNullOrWhiteSpace(LastName);
}
