using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Transactions;
using BankDash.Domain.Enums;
using MediatR;

namespace BankDash.Application.UseCases.Transactions.GetTransactions;

public record GetTransactionsQuery(
    Guid? AccountId = null,
    DateTime? From = null,
    DateTime? To = null,
    decimal? MinAmount = null,
    decimal? MaxAmount = null,
    TransactionType? Type = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<TransactionDto>>;
