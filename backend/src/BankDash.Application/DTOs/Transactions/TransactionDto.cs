namespace BankDash.Application.DTOs.Transactions;

public record TransactionDto(
    Guid Id,
    Guid AccountId,
    decimal Amount,
    string Currency,
    string Type,
    string Description,
    decimal BalanceAfter,
    DateTime ExecutedAt);
