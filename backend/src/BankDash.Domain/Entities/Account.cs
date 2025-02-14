using BankDash.Domain.Enums;
using BankDash.Domain.ValueObjects;

namespace BankDash.Domain.Entities;

public class Account
{
    public Guid Id { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;
    public string ClientName { get; private set; } = string.Empty;
    public string ClientEmail { get; private set; } = string.Empty;
    public Money Balance { get; private set; }
    public AccountStatus Status { get; private set; }
    public DateTime OpenedAt { get; private set; }

    public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();
    private readonly List<Transaction> _transactions = new();

    private Account() { }

    public static Account Create(string clientName, string clientEmail, string currency = "XAF")
    {
        return new Account
        {
            Id = Guid.NewGuid(),
            AccountNumber = GenerateAccountNumber(),
            ClientName = clientName,
            ClientEmail = clientEmail.ToLowerInvariant(),
            Balance = Money.Of(0, currency),
            Status = AccountStatus.Active,
            OpenedAt = DateTime.UtcNow
        };
    }

    public void Suspend() => Status = AccountStatus.Suspended;
    public void Activate() => Status = AccountStatus.Active;

    public void ApplyTransaction(Transaction transaction)
    {
        if (transaction.Type == TransactionType.Credit)
            Balance = Balance + transaction.Amount;
        else
            Balance = Money.Of(Balance.Amount - transaction.Amount.Amount, Balance.Currency);
    }

    private static string GenerateAccountNumber()
    {
        return $"BD{DateTime.UtcNow:yyyyMM}{Random.Shared.Next(10000, 99999)}";
    }
}
