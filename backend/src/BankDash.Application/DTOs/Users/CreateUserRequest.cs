namespace BankDash.Application.DTOs.Users;

public record CreateUserRequest(string Email, string Password, string FirstName, string LastName, string Role);
