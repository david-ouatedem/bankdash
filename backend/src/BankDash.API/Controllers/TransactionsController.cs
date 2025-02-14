using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Transactions;
using BankDash.Application.UseCases.Transactions.ExportTransactionsCsv;
using BankDash.Application.UseCases.Transactions.GetTransactions;
using BankDash.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankDash.API.Controllers;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TransactionsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<PagedResult<TransactionDto>>> GetAll(
        [FromQuery] Guid? accountId,
        [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        [FromQuery] decimal? minAmount, [FromQuery] decimal? maxAmount,
        [FromQuery] TransactionType? type,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        return Ok(await _mediator.Send(
            new GetTransactionsQuery(accountId, from, to, minAmount, maxAmount, type, page, pageSize), ct));
    }

    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [FromQuery] Guid? accountId, [FromQuery] DateTime? from, [FromQuery] DateTime? to,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new ExportTransactionsCsvQuery(accountId, from, to), ct);
        return File(result.Content, result.ContentType, result.FileName);
    }
}
