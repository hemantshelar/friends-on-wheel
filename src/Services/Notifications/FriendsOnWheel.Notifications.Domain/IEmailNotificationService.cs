using FriendsOnWheel.Contracts.Dtos;

namespace FriendsOnWheel.Notifications.Domain;

public interface IEmailNotificationService
{
    Task SendMembershipDecisionAsync(
        MembershipDecisionNotificationRequest request,
        CancellationToken cancellationToken = default);

    Task SendEventInvitationAsync(
        EventInvitationNotificationRequest request,
        CancellationToken cancellationToken = default);

    Task SendAsync(SendEmailRequest request, CancellationToken cancellationToken = default);
}
