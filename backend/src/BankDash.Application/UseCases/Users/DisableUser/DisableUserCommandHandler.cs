using BankDash.Application.Common.Exceptions;
using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Users.DisableUser;

public class DisableUserCommandHandler : IRequestHandler<DisableUserCommand>
{
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public DisableUserCommandHandler(IUserRepository users, IUnitOfWork uow)
    {
        _users = users;
        _uow = uow;
    }

    public async Task Handle(DisableUserCommand request, CancellationToken ct)
    {
        var user = await _users.GetByIdAsync(request.UserId, ct)
            ?? throw new NotFoundException(nameof(User), request.UserId);
        user.Disable();
        _users.Update(user);
        await _uow.SaveChangesAsync(ct);
    }
}
