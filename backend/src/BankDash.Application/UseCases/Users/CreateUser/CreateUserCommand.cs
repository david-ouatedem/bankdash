using BankDash.Application.DTOs.Users;
using MediatR;

namespace BankDash.Application.UseCases.Users.CreateUser;

public record CreateUserCommand(string Email, string Password, string FirstName, string LastName, string Role) : IRequest<UserDto>;
