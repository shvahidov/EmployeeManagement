using Domain.Entities;
using MediatR;

namespace Application.Features.Users.Management.GetUserById;

public class GetUserByIdRequest : IRequest<User?>
{
    public Guid Id { get; set; }
}
