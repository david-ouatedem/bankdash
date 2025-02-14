using MediatR;

namespace BankDash.Application.UseCases.Users.AssignRole;

public record AssignRoleCommand(Guid UserId, string Role) : IRequest;
