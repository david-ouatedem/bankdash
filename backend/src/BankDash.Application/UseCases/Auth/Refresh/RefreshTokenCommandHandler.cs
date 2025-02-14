using BankDash.Application.Common.Exceptions;
using BankDash.Application.Common.Interfaces;
using BankDash.Application.DTOs.Auth;
using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Auth.Refresh;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, LoginResponse>
{
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;
    private readonly IUnitOfWork _uow;

    public RefreshTokenCommandHandler(IUserRepository users, IJwtService jwt, IUnitOfWork uow)
    {
        _users = users;
        _jwt = jwt;
        _uow = uow;
    }

    public async Task<LoginResponse> Handle(RefreshTokenCommand request, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(User), request.UserId);

        if (!user.IsActive) throw new ForbiddenException("Account is disabled.");

        var expectedHash = _jwt.HashToken(request.RefreshToken);
        if (user.RefreshTokenHash != expectedHash || user.RefreshTokenExpiry < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var accessToken = _jwt.GenerateAccessToken(user);
        var newRefreshToken = _jwt.GenerateRefreshToken();
        user.SetRefreshToken(_jwt.HashToken(newRefreshToken), DateTime.UtcNow.AddDays(7));
        _users.Update(user);
        await _uow.SaveChangesAsync(ct);

        return new LoginResponse(accessToken, newRefreshToken, user.Email, user.FirstName, user.LastName, user.Role.ToString());
    }
}
