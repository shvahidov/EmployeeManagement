namespace Application.Features.Auth.Login;

public sealed record AuthenticatedUser(
    Guid Id,
    string Email,
    string Role);
