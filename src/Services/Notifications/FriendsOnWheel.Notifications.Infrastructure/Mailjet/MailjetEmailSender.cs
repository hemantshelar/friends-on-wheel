using FriendsOnWheel.Contracts.Options;
using FriendsOnWheel.Notifications.Domain;
using Mailjet.Client;
using Mailjet.Client.TransactionalEmails;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FriendsOnWheel.Notifications.Infrastructure.Mailjet;

public class MailjetEmailSender : IEmailSender
{
    private readonly MailjetOptions _options;
    private readonly ILogger<MailjetEmailSender> _logger;

    public MailjetEmailSender(IOptions<MailjetOptions> options, ILogger<MailjetEmailSender> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken = default)
    {
        var client = new MailjetClient(_options.ApiKey, _options.ApiSecret);

        var request = new TransactionalEmailBuilder()
            .WithFrom(new SendContact(_options.FromEmail, _options.FromName))
            .WithTo(new SendContact(message.ToEmail))
            .WithSubject(message.Subject)
            .WithTextPart(message.Body)
            .Build();

        var response = await client.SendTransactionalEmailAsync(request);

        if (!response.Messages.Any(x => x.Status == "success"))
        {
            _logger.LogError("Mailjet send failed for {ToEmail}", message.ToEmail);
            throw new InvalidOperationException($"Mailjet failed to send email to '{message.ToEmail}'.");
        }
    }
}
