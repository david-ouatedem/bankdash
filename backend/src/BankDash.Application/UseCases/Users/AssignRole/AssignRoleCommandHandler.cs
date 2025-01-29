using BankDash.Application.Common.Exceptions;
using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Users.AssignRole;

public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public AssignRoleCommandHandler(IUserRepository users, IUnitOfWork uow)
    {
        _users = users;
        _uow = uow;
    }

    public async Task Handle(AssignRoleCommand request, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(User), request.UserId);
        user.AssignRole(Enum.Parse<UserRole>(request.Role));
        _users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }
}
