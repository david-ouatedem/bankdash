using BankDash.Application.Common.Models;
using BankDash.Domain.Interfaces;
using MediatR;

namespace BankDash.Application.UseCases.ActivityLogs.GetActivityLogs;

public class GetActivityLogsQueryHandler : IRequestHandler<GetActivityLogsQuery, PagedResult<ActivityLogDto>>
{
    private readonly IActivityLogRepository _logs;

    public GetActivityLogsQueryHandler(IActivityLogRepository logs) => _logs = logs;

    public async Task<PagedResult<ActivityLogDto>> Handle(GetActivityLogsQuery request, CancellationToken ct)
    {
        var (items, total) = await _logs.GetPagedAsync(request.Page, request.PageSize, ct);
        var dtos = items.Select(l => new ActivityLogDto(
            l.Id, l.UserId, l.UserEmail, l.Action, l.Resource, l.IpAddress, l.OccurredAt)).ToList();
        return new PagedResult<ActivityLogDto>(dtos, request.Page, request.PageSize, total);
    }
}
