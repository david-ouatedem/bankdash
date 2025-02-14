namespace BankDash.Application.DTOs.Auth;

public record LoginResponse(
    string AccessToken,
    string RefreshToken,
    string Email,
    string FirstName,
    string LastName,
    string Role);
