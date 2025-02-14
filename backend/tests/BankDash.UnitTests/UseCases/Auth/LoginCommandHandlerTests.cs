using BankDash.Application.Common.Exceptions;
using BankDash.Application.Common.Interfaces;
using BankDash.Application.UseCases.Auth.Login;
using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace BankDash.UnitTests.UseCases.Auth;

public class LoginCommandHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IJwtService _jwt = Substitute.For<IJwtService>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _handler = new LoginCommandHandler(_users, _jwt, _hasher, _uow);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ReturnsLoginResponse()
    {
        var user = User.Create("test@test.com", "John", "Doe", "hashedpw", UserRole.Analyst);
        _users.GetByEmailAsync("test@test.com", default).Returns(user);
        _hasher.Verify("password123", user.PasswordHash).Returns(true);
        _jwt.GenerateAccessToken(user).Returns("access-token");
        _jwt.GenerateRefreshToken().Returns("refresh-token");
        _jwt.HashToken("refresh-token").Returns("hashed-refresh");

        var result = await _handler.Handle(new LoginCommand("test@test.com", "password123"), default);

        result.AccessToken.Should().Be("access-token");
        result.Email.Should().Be("test@test.com");
        result.Role.Should().Be("Analyst");
    }

    [Fact]
    public async Task Handle_UserNotFound_ThrowsNotFoundException()
    {
        _users.GetByEmailAsync("unknown@test.com", default).Returns((User?)null);

        var act = () => _handler.Handle(new LoginCommand("unknown@test.com", "password"), default);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorizedAccessException()
    {
        var user = User.Create("test@test.com", "John", "Doe", "hashedpw", UserRole.Analyst);
        _users.GetByEmailAsync("test@test.com", default).Returns(user);
        _hasher.Verify("wrongpassword", user.PasswordHash).Returns(false);

        var act = () => _handler.Handle(new LoginCommand("test@test.com", "wrongpassword"), default);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }

    [Fact]
    public async Task Handle_DisabledUser_ThrowsForbiddenException()
    {
        var user = User.Create("test@test.com", "John", "Doe", "hashedpw", UserRole.Analyst);
        user.Disable();
        _users.GetByEmailAsync("test@test.com", default).Returns(user);

        var act = () => _handler.Handle(new LoginCommand("test@test.com", "password"), default);

        await act.Should().ThrowAsync<ForbiddenException>();
    }
}
