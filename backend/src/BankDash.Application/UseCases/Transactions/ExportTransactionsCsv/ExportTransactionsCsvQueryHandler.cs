using System.Globalization;
using System.Text;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Transactions.ExportTransactionsCsv;

public class ExportTransactionsCsvQueryHandler : IRequestHandler<ExportTransactionsCsvQuery, ExportResult>
{
    private readonly ITransactionRepository _transactions;

    public ExportTransactionsCsvQueryHandler(ITransactionRepository transactions) => _transactions = transactions;

    public async Task<ExportResult> Handle(ExportTransactionsCsvQuery request, CancellationToken ct)
    {
        var items = await _transactions.GetAllForExportAsync(request.AccountId, request.From, request.To, ct);

        var sb = new StringBuilder();
        sb.AppendLine("Id,AccountId,Amount,Currency,Type,Description,BalanceAfter,ExecutedAt");

        foreach (var t in items)
        {
            sb.AppendLine(string.Join(",",
                t.Id, t.AccountId,
                t.Amount.Amount.ToString(CultureInfo.InvariantCulture),
                t.Amount.Currency, t.Type,
                $"\"{t.Description.Replace("\"", "\"\"")}\"",
                t.BalanceAfter.ToString(CultureInfo.InvariantCulture),
                t.ExecutedAt.ToString("o")));
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return new ExportResult(bytes, $"transactions_{DateTime.UtcNow:yyyyMMdd}.csv", "text/csv");
    }
}
