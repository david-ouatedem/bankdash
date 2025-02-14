using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Transactions;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Transactions.GetTransactions;

public class GetTransactionsQueryHandler : IRequestHandler<GetTransactionsQuery, PagedResult<TransactionDto>>
{
    private readonly ITransactionRepository _transactions;

    public GetTransactionsQueryHandler(ITransactionRepository transactions) => _transactions = transactions;

    public async Task<PagedResult<TransactionDto>> Handle(GetTransactionsQuery request, CancellationToken ct)
    {
        var (items, total) = await _transactions.GetFilteredAsync(
            request.AccountId, request.From, request.To,
            request.MinAmount, request.MaxAmount, request.Type,
            request.Page, request.PageSize, ct);

        var dtos = items.Select(t => new TransactionDto(
            t.Id, t.AccountId, t.Amount.Amount, t.Amount.Currency,
            t.Type.ToString(), t.Description, t.BalanceAfter, t.ExecutedAt)).ToList();

        return new PagedResult<TransactionDto>(dtos, request.Page, request.PageSize, total);
    }
}
