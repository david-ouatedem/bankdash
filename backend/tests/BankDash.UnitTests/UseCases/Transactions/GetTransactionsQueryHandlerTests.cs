using BankDash.Application.UseCases.Transactions.GetTransactions;
using BankDash.Domain.Entities;
using BankDash.Domain.Enums;
using BankDash.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace BankDash.UnitTests.UseCases.Transactions;

public class GetTransactionsQueryHandlerTests
{
    private readonly ITransactionRepository _transactions = Substitute.For<ITransactionRepository>();
    private readonly GetTransactionsQueryHandler _handler;

    public GetTransactionsQueryHandlerTests()
    {
        _handler = new GetTransactionsQueryHandler(_transactions);
    }

    [Fact]
    public async Task Handle_ReturnsPagedResult()
    {
        var accountId = Guid.NewGuid();
        var tx = Transaction.Create(accountId, 100, "XAF", TransactionType.Credit, "Test", 100);
        _transactions.GetFilteredAsync(null, null, null, null, null, null, 1, 20, default)
            .Returns(((IReadOnlyList<Transaction>)[tx], 1));

        var result = await _handler.Handle(new GetTransactionsQuery(), default);

        result.TotalCount.Should().Be(1);
        result.Data.Should().HaveCount(1);
        result.Data[0].Type.Should().Be("Credit");
    }

    [Fact]
    public async Task Handle_WithFilters_PassesFiltersToRepository()
    {
        var accountId = Guid.NewGuid();
        _transactions.GetFilteredAsync(accountId, null, null, null, null, TransactionType.Debit, 2, 10, default)
            .Returns(((IReadOnlyList<Transaction>)[], 0));

        var result = await _handler.Handle(
            new GetTransactionsQuery(accountId, Type: TransactionType.Debit, Page: 2, PageSize: 10), default);

        result.TotalCount.Should().Be(0);
        result.Page.Should().Be(2);
        result.PageSize.Should().Be(10);
    }
}
