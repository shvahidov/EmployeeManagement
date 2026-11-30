using Application.Features.Users.Management.CreateUser;
using Application.Features.Users.Management.UpdateUser;
using AutoMapper;
using Domain.Entities;

namespace Application.Features.Users.Management.Mappings;

public class UserMappingProfile : Profile
{
    public UserMappingProfile()
    {
        CreateMap<CreateUserRequest, User>()
            .ForMember(
                destination => destination.Id,
                options => options.MapFrom(_ => Guid.NewGuid()))
            .ForMember(
                destination => destination.PasswordHash,
                options => options.Ignore())
            .ForMember(
                destination => destination.Department,
                options => options.Ignore())
            .ForMember(
                destination => destination.Position,
                options => options.Ignore())
            .ForMember(
                destination => destination.HasEmployeeProfile,
                options => options.Ignore());

        CreateMap<UpdateUserRequest, User>()
            .ForMember(
                destination => destination.Id,
                options => options.Ignore())
            .ForMember(
                destination => destination.PasswordHash,
                options => options.Ignore())
            .ForMember(
                destination => destination.Role,
                options => options.Ignore())
            .ForMember(
                destination => destination.Department,
                options => options.Ignore())
            .ForMember(
                destination => destination.Position,
                options => options.Ignore())
            .ForMember(
                destination => destination.HasEmployeeProfile,
                options => options.Ignore());

        CreateMap<User, UpdateUserRequest>()
            .ForMember(
                destination => destination.NewPassword,
                options => options.Ignore());
    }
}
