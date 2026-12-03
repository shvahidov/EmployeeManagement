using MediatR;

namespace Application.Features.Users.Management.DeleteUser;

public sealed record DeleteUserCommand(Guid Id) : IRequest<bool>;
