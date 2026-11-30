namespace Application.Features.Departments.GetDepartments;

public sealed record DepartmentListItem(
    Guid Id,
    string Name,
    string? Description);

public sealed class GetDepartmentsResponse
{
    public IReadOnlyList<DepartmentListItem> Departments { get; init; } = [];
}
