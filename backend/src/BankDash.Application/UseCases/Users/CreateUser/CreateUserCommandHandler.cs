using BankDash.Application.Common.Exceptions;
using BankDash.Application.Common.Interfaces;
using BankDash.Application.DTOs.Users;
using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Users.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IUnitOfWork _uow;

    public CreateUserCommandHandler(IUserRepository users, IPasswordHasher hasher, IUnitOfWork uow)
    {
        _users = users;
        _hasher = hasher;
        _uow = uow;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken ct)
    {
        if (await _users.ExistsByEmailAsync(request.Email, ct))
            throw new ConflictException($"Email {request.Email} already exists.");

        var role = Enum.Parse<UserRole>(request.Role);
        var user = User.Create(request.Email, request.FirstName, request.LastName, _hasher.Hash(request.Password), role);
        await _users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return new UserDto(user.Id, user.Email, user.FirstName, user.LastName, user.Role.ToString(), user.IsActive, user.CreatedAt);
    }
}
