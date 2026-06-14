namespace FriendsOnWheel.Contracts.Dtos;

public class MembershipDecisionNotificationRequest
{
    public string ToEmail { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public bool Approved { get; set; }
}
