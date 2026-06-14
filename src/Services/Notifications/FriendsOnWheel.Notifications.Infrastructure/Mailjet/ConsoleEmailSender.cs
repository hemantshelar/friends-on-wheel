using FriendsOnWheel.Notifications.Domain;
using Microsoft.Extensions.Logging;

namespace FriendsOnWheel.Notifications.Infrastructure.Mailjet;

public class ConsoleEmailSender(ILogger<ConsoleEmailSender> logger) : IEmailSender
{
    public Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Email (console mode): To={ToEmail}, Subject={Subject}, Body={Body}",
            message.ToEmail,
            message.Subject,
            message.Body);

        return Task.CompletedTask;
    }
}
