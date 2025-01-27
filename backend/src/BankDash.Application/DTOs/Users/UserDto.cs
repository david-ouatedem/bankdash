namespace BankDash.Application.DTOs.Users;

public record UserDto(Guid Id, string Email, string FirstName, string LastName, string Role, bool IsActive, DateTime CreatedAt);
