using BankDash.Application.Common.Models;
using MediatR;

namespace BankDash.Application.UseCases.ActivityLogs.GetActivityLogs;

public record ActivityLogDto(Guid Id, Guid UserId, string UserEmail, string Action, string Resource, string? IpAddress, DateTime OccurredAt);
public record GetActivityLogsQuery(int Page = 1, int PageSize = 20) : IRequest<PagedResult<ActivityLogDto>>;
