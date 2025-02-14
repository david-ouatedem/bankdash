using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Users;
using BankDash.Application.UseCases.Users.AssignRole;
using BankDash.Application.UseCases.Users.CreateUser;
using BankDash.Application.UseCases.Users.DisableUser;
using BankDash.Application.UseCases.Users.GetUsers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankDash.API.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Admin")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<PagedResult<UserDto>>> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        return Ok(await _mediator.Send(new GetUsersQuery(page, pageSize), ct));
    }

    [HttpPost]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var result = await _mediator.Send(
            new CreateUserCommand(request.Email, request.Password, request.FirstName, request.LastName, request.Role), ct);
        return CreatedAtAction(nameof(GetAll), new { result.Id }, result);
    }

    [HttpPatch("{id:guid}/disable")]
    public async Task<IActionResult> Disable(Guid id, CancellationToken ct)
    {
        await _mediator.Send(new DisableUserCommand(id), ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/role")]
    public async Task<IActionResult> AssignRole(Guid id, [FromBody] AssignRoleRequest request, CancellationToken ct)
    {
        await _mediator.Send(new AssignRoleCommand(id, request.Role), ct);
        return NoContent();
    }
}

public record AssignRoleRequest(string Role);
