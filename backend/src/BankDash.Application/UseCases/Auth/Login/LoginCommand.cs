using BankDash.Application.DTOs.Auth;
using MediatR;

namespace BankDash.Application.UseCases.Auth.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
