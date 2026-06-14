using FriendsOnWheel.Contracts.Dtos;

namespace FriendsOnWheel.Events.Domain;

public interface INotificationsClient
{
    Task SendEventInvitationAsync(
        EventInvitationNotificationRequest request,
        CancellationToken cancellationToken = default);
}
