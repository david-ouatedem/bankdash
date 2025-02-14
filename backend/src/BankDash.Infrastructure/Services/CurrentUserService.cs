using System.Security.Claims;
using BankDash.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace BankDash.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _http;

    public CurrentUserService(IHttpContextAccessor http) => _http = http;

    public Guid? UserId
    {
        get
        {
            var id = _http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? _http.HttpContext?.User.FindFirstValue("sub");
            return Guid.TryParse(id, out var guid) ? guid : null;
        }
    }

    public string? Email => _http.HttpContext?.User.FindFirstValue(ClaimTypes.Email)
                            ?? _http.HttpContext?.User.FindFirstValue("email");

    public string? Role => _http.HttpContext?.User.FindFirstValue(ClaimTypes.Role);
}
