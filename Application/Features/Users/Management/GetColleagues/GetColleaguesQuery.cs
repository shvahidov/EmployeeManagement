using Domain.Enums;
using MediatR;

namespace Application.Features.Users.Management.GetColleagues;

public record GetColleaguesQuery(
    string? SearchTerm = null,
    Guid? DepartmentId = null,
    bool OnlyActive = false,
    int PageIndex = 1,
    int PageSize = 12)
    : IRequest<GetColleaguesResponse>;
