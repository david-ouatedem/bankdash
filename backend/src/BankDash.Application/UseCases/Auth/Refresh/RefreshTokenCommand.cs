using BankDash.Application.DTOs.Auth;
using MediatR;

namespace BankDash.Application.UseCases.Auth.Refresh;

public record RefreshTokenCommand(string RefreshToken, Guid UserId) : IRequest<LoginResponse>;
