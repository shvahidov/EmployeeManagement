using Domain.Enums;

namespace Application.Features.Users.Management.GetProfile;

public sealed record GetProfileResponse(
    Guid Id,
    string FirstName,
    string LastName,
    string? MiddleName,
    string Email,
    string? Phone,
    DateOnly BirthDate,
    DateOnly HireDate,
    decimal Salary,
    EmployeeStatus Status,
    string DepartmentName,
    string PositionName);
