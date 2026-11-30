using MediatR;

namespace Application.Features.Users.Management.GetColleagues;

public record GetColleaguesQuery(
    string? SearchTerm = null,
    Guid? DepartmentId = null)
    : IRequest<GetColleaguesResponse>;
