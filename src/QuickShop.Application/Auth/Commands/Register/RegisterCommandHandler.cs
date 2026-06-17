using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Auth.Dtos;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;
using QuickShop.Domain.Entities;
using QuickShop.Domain.Enums;

namespace QuickShop.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken)
            .ConfigureAwait(false);

        if (emailExists)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["Email"] = ["Email is already registered."]
            });

        var user = new User
        {
            Email = request.Email.ToLowerInvariant(),
            PasswordHash = _passwordHasher.Hash(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = UserRole.Customer
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var refreshToken = await _tokenService.CreateRefreshTokenAsync(user.Id, cancellationToken)
            .ConfigureAwait(false);

        return new AuthResponseDto(
            _tokenService.GenerateAccessToken(user),
            refreshToken.Token,
            refreshToken.ExpiresAt,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.ToString()));
    }
}