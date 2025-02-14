using BankDash.Application.Common.Exceptions;
using BankDash.Application.Common.Interfaces;
using BankDash.Application.DTOs.Auth;
using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Auth.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, LoginResponse>
{
    private readonly IUserRepository _users;
    private readonly IJwtService _jwt;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public RegisterCommandHandler(IUserRepository users, IJwtService jwt, IPasswordHasher hasher, IUnitOfWork uow)
    {
        _users = users;
        _jwt = jwt;
        _hasher = hasher;
        _uow = uow;
    }

    public async Task<LoginResponse> Handle(RegisterCommand request, CancellationToken ct)
    {
        if (await _users.ExistsByEmailAsync(request.Email, ct))
            throw new ConflictException($"Email {request.Email} is already registered.");

        var role = Enum.Parse<UserRole>(request.Role);
        var hash = _hasher.Hash(request.Password);
        var user = User.Create(request.Email, request.FirstName, request.LastName, hash, role);

        var accessToken = _jwt.GenerateAccessToken(user);
        var refreshToken = _jwt.GenerateRefreshToken();
        user.SetRefreshToken(_jwt.HashToken(refreshToken), DateTime.UtcNow.AddDays(7));

        await _users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return new LoginResponse(accessToken, refreshToken, user.Email, user.FirstName, user.LastName, user.Role.ToString());
    }
}
