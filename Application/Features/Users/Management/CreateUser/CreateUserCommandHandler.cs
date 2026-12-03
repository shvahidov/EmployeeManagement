using Application.Interfaces;
using AutoMapper;
using Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Users.Management.CreateUser;

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, CreateUserResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher<User> _passwordHasher;

    public CreateUserCommandHandler(
        IApplicationDbContext context,
        IMapper mapper,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _mapper = mapper;
        _passwordHasher = passwordHasher;
    }

    public async Task<CreateUserResponse> Handle(
        CreateUserCommand request,
        CancellationToken cancellationToken)
    {
        request.Email = request.Email.Trim().ToLowerInvariant();
        request.FirstName = request.FirstName.Trim();
        request.LastName = request.LastName.Trim();
        request.MiddleName = request.MiddleName?.Trim();
        request.Phone = request.Phone?.Trim();

        var emailTaken = await _context.Users
            .AnyAsync(user => user.Email == request.Email, cancellationToken);

        if (emailTaken)
        {
            throw new InvalidOperationException(
                "Пользователь с таким email уже существует.");
        }

        var user = _mapper.Map<User>(request);

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        _context.Users.Add(user);

        await _context.SaveChangesAsync(cancellationToken);

        return new CreateUserResponse
        {
            Id = user.Id
        };
    }
}
