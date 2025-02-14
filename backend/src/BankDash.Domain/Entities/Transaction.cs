using BankDash.Domain.Enums;
using BankDash.Domain.ValueObjects;

namespace BankDash.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }
    public Guid AccountId { get; private set; }
    public Money Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal BalanceAfter { get; private set; }
    public DateTime ExecutedAt { get; private set; }

    private Transaction() { }

    public static Transaction Create(Guid accountId, decimal amount, string currency, TransactionType type, string description, decimal balanceAfter)
    {
        return new Transaction
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            Amount = Money.Of(amount, currency),
            Type = type,
            Description = description,
            BalanceAfter = balanceAfter,
            ExecutedAt = DateTime.UtcNow
        };
    }
}
