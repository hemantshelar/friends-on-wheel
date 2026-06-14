namespace FriendsOnWheel.Contracts.Dtos;

public class EventInvitationNotificationRequest
{
    public string ToEmail { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string EventTitle { get; set; } = string.Empty;

    public string? EventLocation { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset? EndsAt { get; set; }
}
