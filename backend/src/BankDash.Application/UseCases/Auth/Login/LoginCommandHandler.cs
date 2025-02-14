using BankDash.Application.Common.Exceptions;
using BankDash.Application.Common.Interfaces;
using BankDash.Application.DTOs.Auth;
using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Auth.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public LoginCommandHandler(IUserRepository users, IJwtService jwt, IPasswordHasher hasher, IUnitOfWork uow)
    {
        _users = users;
        _jwt = jwt;
        _hasher = hasher;
        _uow = uow;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken ct)
    {
        var user = await _users.GetByEmailAsync(request.Email, ct)
            ?? throw new NotFoundException(nameof(User), request.Email);

        if (!user.IsActive)
            throw new ForbiddenException("Account is disabled.");

        if (!_hasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken();
        user.SetRefreshToken(_jwt.HashToken(refreshToken), DateTime.UtcNow.AddDays(7));
        _users.Update(user);
        await _uow.SaveChangesAsync(ct);

        return new LoginResponse(accessToken, refreshToken, user.Email, user.FirstName, user.LastName, user.Role.ToString());
    }
}
