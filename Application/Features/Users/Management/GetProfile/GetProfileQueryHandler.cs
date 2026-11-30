using Application.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.GetProfile;

public class GetProfileQueryHandler
    : IRequestHandler<GetProfileQuery, GetProfileResponse?>
{
    private readonly IApplicationDbContext _context;

    public GetProfileQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<GetProfileResponse?> Handle(
        GetProfileQuery request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .AsNoTracking()
            .Include(item => item.Department)
            .Include(item => item.Position)
            .SingleOrDefaultAsync(
                item => item.Email == email,
                cancellationToken);

        if (user is null || !user.HasEmployeeProfile)
        {
            return null;
        }

        return new GetProfileResponse(
            user.Id,
            user.FirstName!,
            user.LastName!,
            user.MiddleName,
            user.Email,
            user.Phone,
            user.BirthDate ?? DateOnly.MinValue,
            user.HireDate ?? DateOnly.MinValue,
            user.Salary ?? 0m,
            user.Status ?? Domain.Enums.EmployeeStatus.Active,
            user.Department?.Name ?? "—",
            user.Position?.Name ?? "—");
    }
}
