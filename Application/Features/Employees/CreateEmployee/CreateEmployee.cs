using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.Employees.CreateEmployee;

public class CreateEmployee : IRequestHandler<CreateEmployeeRequest, CreateEmployeeResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateEmployee(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<CreateEmployeeResponse> Handle(
        CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        request.FirstName = request.FirstName.Trim();
        request.LastName = request.LastName.Trim();
        request.MiddleName = request.MiddleName?.Trim();
        request.Email = request.Email.Trim();
        request.Phone = request.Phone?.Trim();

        var employee = _mapper.Map<Employee>(request);

        _context.Employees.Add(employee);

        await _context.SaveChangesAsync(cancellationToken);

        return new CreateEmployeeResponse
        {
            Id = employee.Id
        };
    }
}