using MediatR;

namespace Application.Features.Auth.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string LastName,
    string FirstName,
    string? MiddleName,
    string Phone,
    DateOnly BirthDate) : IRequest<RegisterResponse>;
