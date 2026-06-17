using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Auth.Dtos;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;

namespace QuickShop.Application.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IDateTimeService _dateTime;

    public RefreshTokenCommandHandler(
        IApplicationDbContext context,
        ITokenService tokenService,
        IDateTimeService dateTime)
    {
        _context = context;
        _tokenService = tokenService;
        _dateTime = dateTime;
    }

    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var storedToken = await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.Token == request.RefreshToken, cancellationToken)
            .ConfigureAwait(false);

        if (storedToken is null || storedToken.IsRevoked || storedToken.ExpiresAt <= _dateTime.UtcNow)
            throw new UnauthorizedException("Invalid or expired refresh token.");

        storedToken.IsRevoked = true;

        var newRefreshToken = await _tokenService.CreateRefreshTokenAsync(storedToken.UserId, cancellationToken)
            .ConfigureAwait(false);

        await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var user = storedToken.User;
        return new AuthResponseDto(
            _tokenService.GenerateAccessToken(user),
            newRefreshToken.Token,
            newRefreshToken.ExpiresAt,
            new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.ToString()));
    }
}