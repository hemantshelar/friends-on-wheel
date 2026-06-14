namespace FriendsOnWheel.Notifications.Domain;

public interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default);
}
