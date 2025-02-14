using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Users;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.Users.GetUsers;

public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, PagedResult<UserDto>>
{
    private readonly IUserRepository _users;

    public GetUsersQueryHandler(IUserRepository users) => _users = users;

    public async Task<PagedResult<UserDto>> Handle(GetUsersQuery request, CancellationToken ct)
    {
        var all = await _users.GetAllAsync(ct);
        var total = all.Count;
        var items = all
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserDto(u.Id, u.Email, u.FirstName, u.LastName, u.Role.ToString(), u.IsActive, u.CreatedAt))
            .ToList();
        return new PagedResult<UserDto>(items, request.Page, request.PageSize, total);
    }
}
