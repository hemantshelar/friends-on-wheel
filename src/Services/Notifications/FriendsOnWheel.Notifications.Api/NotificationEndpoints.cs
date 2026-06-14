using FriendsOnWheel.Contracts.Dtos;
using FriendsOnWheel.Notifications.Domain;

namespace FriendsOnWheel.Notifications.Api;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/notifications");

        group.MapPost("/membership-decision", async (
            MembershipDecisionNotificationRequest request,
            IEmailNotificationService notificationService,
            CancellationToken cancellationToken) =>
        {
            await notificationService.SendMembershipDecisionAsync(request, cancellationToken);
            return Results.Accepted();
        });

        group.MapPost("/event-invitation", async (
            EventInvitationNotificationRequest request,
            IEmailNotificationService notificationService,
            CancellationToken cancellationToken) =>
        {
            await notificationService.SendEventInvitationAsync(request, cancellationToken);
            return Results.Accepted();
        });

        group.MapPost("/send", async (
            SendEmailRequest request,
            IEmailNotificationService notificationService,
            CancellationToken cancellationToken) =>
        {
            await notificationService.SendAsync(request, cancellationToken);
            return Results.Accepted();
        });

        return app;
    }
}
