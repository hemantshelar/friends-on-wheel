using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Persistence.Entities;

public class EmailOutboxEntity
{
    public Guid Id { get; set; }

    public string ToEmail { get; set; } = string.Empty;

    public string Subject { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public EmailOutboxStatus Status { get; set; }

    public string? ErrorMessage { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? SentAt { get; set; }
}
