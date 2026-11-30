using MediatR;

namespace Application.Features.Users.Management.DeleteUser;

public class DeleteUserRequest : IRequest<bool>
{
    public Guid Id { get; set; }
}
