using BankDash.Application.Common.Models;
using BankDash.Application.DTOs.Users;
using MediatR;

namespace BankDash.Application.UseCases.Users.GetUsers;

public record GetUsersQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<UserDto>>;
