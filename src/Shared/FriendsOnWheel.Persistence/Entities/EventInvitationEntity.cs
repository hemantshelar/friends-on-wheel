using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Persistence.Entities;

public class EventInvitationEntity
{
    public Guid Id { get; set; }

    public Guid EventId { get; set; }

    public Guid UserId { get; set; }

    public InvitationStatus Status { get; set; }

    public DateTimeOffset SentAt { get; set; }

    public DateTimeOffset? RespondedAt { get; set; }

    public EventEntity Event { get; set; } = null!;

    public UserEntity User { get; set; } = null!;
}
