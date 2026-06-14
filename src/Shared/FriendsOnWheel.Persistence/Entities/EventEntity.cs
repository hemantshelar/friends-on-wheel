namespace FriendsOnWheel.Persistence.Entities;

public class EventEntity
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? Location { get; set; }

    public DateTimeOffset StartsAt { get; set; }

    public DateTimeOffset? EndsAt { get; set; }

    public Guid CreatedByUserId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public UserEntity CreatedByUser { get; set; } = null!;

    public ICollection<EventInvitationEntity> Invitations { get; set; } = [];
}
