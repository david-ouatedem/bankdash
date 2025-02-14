using MediatR;

namespace BankDash.Application.UseCases.Transactions.ExportTransactionsCsv;

public record ExportResult(byte[] Content, string FileName, string ContentType);
public record ExportTransactionsCsvQuery(Guid? AccountId = null, DateTime? From = null, DateTime? To = null) : IRequest<ExportResult>;
