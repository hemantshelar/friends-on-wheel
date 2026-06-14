using FriendsOnWheel.Contracts.Enums;

namespace FriendsOnWheel.Persistence.Entities;

public class UserEntity
{
    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? GoogleSubjectId { get; set; }

    public UserRole Role { get; set; }

    public UserStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<EventEntity> CreatedEvents { get; set; } = [];

    public ICollection<EventInvitationEntity> Invitations { get; set; } = [];
}
