using Domain.Entities;

namespace Application.Features.Employees.GetEmployee;

public class GetEmployeesResponse
{
    public List<Employee> Employees { get; set; } = [];

    public int TotalEmployees { get; set; }

    public int TotalPages { get; set; }

    public int PageIndex { get; set; }
}