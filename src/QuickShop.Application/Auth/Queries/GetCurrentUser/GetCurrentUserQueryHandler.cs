using MediatR;
using Microsoft.EntityFrameworkCore;
using QuickShop.Application.Auth.Dtos;
using QuickShop.Application.Common.Exceptions;
using QuickShop.Application.Common.Interfaces;

namespace QuickShop.Application.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, UserDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCurrentUserQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<UserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        if (_currentUser.UserId is null)
            throw new UnauthorizedException();

        var user = await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == _currentUser.UserId, cancellationToken)
            .ConfigureAwait(false);

        if (user is null)
            throw new NotFoundException(nameof(Domain.Entities.User), _currentUser.UserId);

        return new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.ToString());
    }
}