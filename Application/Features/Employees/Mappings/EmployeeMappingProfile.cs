using Application.Features.Employees.CreateEmployee;
using Application.Features.Employees.UpdateEmployee;
using AutoMapper;
using Domain.Entities;

namespace Application.Features.Employees.Mappings;

public class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<CreateEmployeeRequest, Employee>()
            .ForMember(
                destination => destination.Id,
                options => options.MapFrom(_ => Guid.NewGuid()))
            .ForMember(
                destination => destination.Department,
                options => options.Ignore())
            .ForMember(
                destination => destination.Position,
                options => options.Ignore());
        
        CreateMap<UpdateEmployeeRequest, Employee>()
            .ForMember(
                destination => destination.Id,
                options => options.Ignore())
            .ForMember(
                destination => destination.Department,
                options => options.Ignore())
            .ForMember(
                destination => destination.Position,
                options => options.Ignore());
        
        CreateMap<Employee, UpdateEmployeeRequest>();
    }
}