using MediatR;

namespace Application.Features.Users.Management.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<Domain.Entities.User?>;
