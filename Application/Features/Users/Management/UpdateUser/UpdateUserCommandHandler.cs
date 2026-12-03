using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.UpdateUser;

public class UpdateUserCommandHandler
    : IRequestHandler<UpdateUserCommand, UpdateUserResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UpdateUserCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<UpdateUserResponse> Handle(
        UpdateUserCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                item => item.Id == request.Id,
                cancellationToken);

        if (user is null)
        {
            throw new KeyNotFoundException("Пользователь не найден.");
        }

        request.Email = request.Email.Trim().ToLowerInvariant();
        request.FirstName = request.FirstName.Trim();
        request.LastName = request.LastName.Trim();
        request.MiddleName = request.MiddleName?.Trim();
        request.Phone = request.Phone?.Trim();

        _mapper.Map(request, user);

        if (!string.IsNullOrWhiteSpace(request.NewPassword))
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user,
                request.NewPassword);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new UpdateUserResponse
        {
            Id = user.Id
        };
    }
}
