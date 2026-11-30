using MediatR;

namespace Application.Features.Users.Management.GetProfile;

public record GetProfileQuery(string Email) : IRequest<GetProfileResponse?>;
