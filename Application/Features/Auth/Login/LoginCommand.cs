using MediatR;

namespace Application.Features.Auth.Login;

public sealed record AuthenticatedUser(
    Guid Id,
    string Email,
    string Role);

public record LoginCommand(
    string Email,
    string Password) : IRequest<AuthenticatedUser?>;
