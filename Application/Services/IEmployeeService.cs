using Domain.Entities;

namespace Application.Services;

public interface IEmployeeService
{
    Task<List<Employee>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Employee?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(
        string email,
        Guid? excludeEmployeeId = null,
        CancellationToken cancellationToken = default);

    Task<List<Department>> GetDepartmentsAsync(
        CancellationToken cancellationToken = default);

    Task<List<Position>> GetPositionsAsync(
        CancellationToken cancellationToken = default);
}