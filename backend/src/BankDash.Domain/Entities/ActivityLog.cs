namespace BankDash.Domain.Entities;

public class ActivityLog
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string UserEmail { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string Resource { get; private set; } = string.Empty;
    public string? IpAddress { get; private set; }
    public DateTime OccurredAt { get; private set; }

    private ActivityLog() { }

    public static ActivityLog Create(Guid userId, string userEmail, string action, string resource, string? ipAddress = null)
    {
        return new ActivityLog
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            UserEmail = userEmail,
            Action = action,
            Resource = resource,
            IpAddress = ipAddress,
            OccurredAt = DateTime.UtcNow
        };
    }
}
