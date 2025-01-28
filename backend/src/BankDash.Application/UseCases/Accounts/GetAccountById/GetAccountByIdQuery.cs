using BankDash.Application.DTOs.Accounts;
using BankDash.Application.DTOs.Transactions;
using MediatR;

namespace BankDash.Application.UseCases.Accounts.GetAccountById;

public record AccountDetailDto(AccountDto Account, IReadOnlyList<TransactionDto> RecentTransactions);
public record GetAccountByIdQuery(Guid Id) : IRequest<AccountDetailDto>;
