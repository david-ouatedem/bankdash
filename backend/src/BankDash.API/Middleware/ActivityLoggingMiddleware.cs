using BankDash.Domain.Entities;
using BankDash.Domain.Interfaces;
using System.Security.Claims;

namespace BankDash.API.Middleware;

public class ActivityLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public ActivityLoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx, IActivityLogRepository logs, IUnitOfWork uow)
    {
        await _next(ctx);

        if (ctx.User.Identity?.IsAuthenticated != true) return;
        if (ctx.Request.Method == HttpMethods.Options) return;

        try
        {
            var userIdStr = ctx.User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? ctx.User.FindFirstValue("sub");
            if (!Guid.TryParse(userIdStr, out var userId)) return;

            var email = ctx.User.FindFirstValue(ClaimTypes.Email)
                        ?? ctx.User.FindFirstValue("email") ?? "unknown";
            var action = ctx.Request.Method;
            var resource = ctx.Request.Path.Value ?? "/";
            var ip = ctx.Connection.RemoteIpAddress?.ToString();

            var log = ActivityLog.Create(userId, email, action, resource, ip);
            await logs.AddAsync(log);
            await uow.SaveChangesAsync();
        }
        catch
        {
            // logging must never break the request
        }
    }
}
