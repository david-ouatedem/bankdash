namespace BankDash.Application.DTOs.Accounts;

public record AccountDto(
    Guid Id,
    string AccountNumber,
    string ClientName,
    string ClientEmail,
    decimal Balance,
    string Currency,
    string Status,
    DateTime OpenedAt);
