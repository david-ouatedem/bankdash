using BankDash.Application.Common.Exceptions;
using BankDash.Application.DTOs.Accounts;
using BankDash.Application.DTOs.Transactions;
using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Accounts.GetAccountById;

public class GetAccountByIdQueryHandler : IRequestHandler<GetAccountByIdQuery, AccountDetailDto>
{
    private readonly IAccountRepository _accounts;
    private readonly ITransactionRepository _transactions;

    public GetAccountByIdQueryHandler(IAccountRepository accounts, ITransactionRepository transactions)
    {
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<AccountDetailDto> Handle(GetAccountByIdQuery request, CancellationToken ct)
    {
        var account = await _accounts.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException(nameof(Account), request.Id);

        var recent = await _transactions.GetByAccountIdAsync(request.Id, 10, ct);

        var accountDto = new AccountDto(
            account.Id, account.AccountNumber, account.ClientName, account.ClientEmail,
            account.Balance.Amount, account.Balance.Currency, account.Status.ToString(), account.OpenedAt);

        var txDtos = recent.Select(t => new TransactionDto(
            t.Id, t.AccountId, t.Amount.Amount, t.Amount.Currency,
            t.Type.ToString(), t.Description, t.BalanceAfter, t.ExecutedAt)).ToList();

        return new AccountDetailDto(accountDto, txDtos);
    }
}
