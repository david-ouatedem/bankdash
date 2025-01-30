using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Accounts;
using BankDash.Application.UseCases.Accounts.GetAccountById;
using BankDash.Application.UseCases.Accounts.GetAccounts;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankDash.API.Controllers;

[ApiController]
[Route("api/accounts")]
[Authorize]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;

    public AccountsController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<PagedResult<AccountDto>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        return Ok(await _mediator.Send(new GetAccountsQuery(page, pageSize, search), ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AccountDetailDto>> GetById(Guid id, CancellationToken ct)
    {
        return Ok(await _mediator.Send(new GetAccountByIdQuery(id), ct));
    }
}
