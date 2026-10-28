using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Employees.UpdateEmployee;

public class UpdateEmployee : IRequestHandler<UpdateEmployeeRequest, UpdateEmployeeResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateEmployee(
        IApplicationDbContext context,
        IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UpdateEmployeeResponse> Handle(
        UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var employee = await _context.Employees
            .FirstOrDefaultAsync(
                e => e.Id == request.Id,
                cancellationToken);

        if (employee is null)
        {
            throw new KeyNotFoundException("Сотрудник не найден.");
        }

        request.FirstName = request.FirstName.Trim();
        request.LastName = request.LastName.Trim();
        request.MiddleName = request.MiddleName?.Trim();
        request.Email = request.Email.Trim();
        request.Phone = request.Phone?.Trim();

        _mapper.Map(request, employee);

        await _context.SaveChangesAsync(cancellationToken);

        return new UpdateEmployeeResponse
        {
            Id = employee.Id
        };
    }
}