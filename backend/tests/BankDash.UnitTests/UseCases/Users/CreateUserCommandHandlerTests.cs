using BankDash.Application.Common.Exceptions;
using BankDash.Application.Common.Interfaces;
using BankDash.Application.UseCases.Users.CreateUser;
using BankDash.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace BankDash.UnitTests.UseCases.Users;

public class CreateUserCommandHandlerTests
{
    private readonly IUserRepository _users = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _hasher = Substitute.For<IPasswordHasher>();
    private readonly IUnitOfWork _uow = Substitute.For<IUnitOfWork>();
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _handler = new CreateUserCommandHandler(_users, _hasher, _uow);
    }

    [Fact]
    public async Task Handle_NewUser_ReturnsUserDto()
    {
        _users.ExistsByEmailAsync("new@bank.com", default).Returns(false);
        _hasher.Hash("Password@1").Returns("hashed");

        var result = await _handler.Handle(
            new CreateUserCommand("new@bank.com", "Password@1", "Jane", "Smith", "Analyst"), default);

        result.Email.Should().Be("new@bank.com");
        result.Role.Should().Be("Analyst");
        result.IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ThrowsConflictException()
    {
        _users.ExistsByEmailAsync("exists@bank.com", default).Returns(true);

        var act = () => _handler.Handle(
            new CreateUserCommand("exists@bank.com", "Password@1", "Jane", "Smith", "Analyst"), default);

        await act.Should().ThrowAsync<ConflictException>();
    }
}
