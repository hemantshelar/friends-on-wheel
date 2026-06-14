namespace FriendsOnWheel.Contracts.Dtos;

public class SendInvitationsRequest
{
    public Guid EventId { get; set; }

    public IReadOnlyList<Guid> UserIds { get; set; } = [];
}
