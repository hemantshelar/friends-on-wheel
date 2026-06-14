using System.Net.Http.Json;
using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Events.Domain;

namespace FriendsOnWheel.Events.Infrastructure;

public class NotificationsClient(HttpClient httpClient) : INotificationsClient
{
    public async Task SendEventInvitationAsync(
        EventInvitationNotificationRequest request,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            "/notifications/event-invitation",
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
}
