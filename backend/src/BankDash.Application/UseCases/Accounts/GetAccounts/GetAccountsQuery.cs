using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Accounts;
using MediatR;

namespace BankDash.Application.UseCases.Accounts.GetAccounts;

public record GetAccountsQuery(int Page = 1, int PageSize = 20, string? Search = null) : IRequest<PagedResult<AccountDto>>;
