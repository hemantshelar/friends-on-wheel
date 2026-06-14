using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Contracts.Dtos;

public class EventInvitationDto
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public Guid UserId { get; set; }

    public string UserEmail { get; set; } = string.Empty;

    public InvitationStatus Status { get; set; }

    public DateTimeOffset SentAt { get; set; }

    public DateTimeOffset? RespondedAt { get; set; }
}
