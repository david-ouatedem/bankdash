using MediatR;

namespace BankDash.Application.UseCases.Users.DisableUser;

public record DisableUserCommand(Guid UserId) : IRequest;
