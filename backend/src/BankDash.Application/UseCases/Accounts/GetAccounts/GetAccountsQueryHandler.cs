using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Accounts;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Accounts.GetAccounts;

public class GetAccountsQueryHandler : IRequestHandler<GetAccountsQuery, PagedResult<AccountDto>>
{
    private readonly IAccountRepository _accounts;

    public GetAccountsQueryHandler(IAccountRepository accounts) => _accounts = accounts;

    public async Task<PagedResult<AccountDto>> Handle(GetAccountsQuery request, CancellationToken ct)
    {
        var (items, total) = await _accounts.GetPagedAsync(request.Page, request.PageSize, request.Search, ct);
        var dtos = items.Select(a => new AccountDto(
            a.Id, a.AccountNumber, a.ClientName, a.ClientEmail,
            a.Balance.Amount, a.Balance.Currency, a.Status.ToString(), a.OpenedAt)).ToList();
        return new PagedResult<AccountDto>(dtos, request.Page, request.PageSize, total);
    }
}
