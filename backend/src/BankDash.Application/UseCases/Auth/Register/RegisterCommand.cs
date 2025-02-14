using BankDash.Application.DTOs.Auth;
using MediatR;

namespace BankDash.Application.UseCases.Auth.Register;

public record RegisterCommand(string Email, string Password, string FirstName, string LastName, string Role) : IRequest<LoginResponse>;
