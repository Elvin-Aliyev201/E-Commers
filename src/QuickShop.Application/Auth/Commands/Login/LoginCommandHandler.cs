using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Auth.Dtos;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;

namespace QuickShop.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken)
            .ConfigureAwait(false);

        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");

        if (!user.IsActive)
            throw new UnauthorizedException("Account is deactivated.");

        var refreshToken = await _tokenService.CreateRefreshTokenAsync(user.Id, cancellationToken)
            .ConfigureAwait(false);

        return new AuthResponseDto(
            _tokenService.GenerateAccessToken(user),
            refreshToken.Token,
            refreshToken.ExpiresAt,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.ToString()));
    }
}