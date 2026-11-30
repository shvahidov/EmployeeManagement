using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.GetUserById;

public class GetUserById
    : IRequestHandler<GetUserByIdRequest, User?>
{
    private readonly IApplicationDbContext _context;

    public GetUserById(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> Handle(
        GetUserByIdRequest request,
        CancellationToken cancellationToken)
    {
        return await _context.Users
            .AsNoTracking()
            .Include(user => user.Department)
            .Include(user => user.Position)
            .FirstOrDefaultAsync(
                user => user.Id == request.Id,
                cancellationToken);
    }
}
