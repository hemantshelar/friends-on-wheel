using FriendsOnWheel.Contracts.Options;
using FriendsOnWheel.Notifications.Application;
using FriendsOnWheel.Notifications.Domain;
using FriendsOnWheel.Notifications.Infrastructure.Mailjet;
using FriendsOnWheel.Notifications.Infrastructure.Templates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FriendsOnWheel.Notifications.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IEmailTemplateService, EmailTemplateService>();
        services.AddScoped<IEmailNotificationService, EmailNotificationService>();

        services.AddSingleton<IEmailSender>(sp =>
        {
            var options = sp.GetRequiredService<IOptions<MailjetOptions>>().Value;
            if (string.IsNullOrWhiteSpace(options.ApiKey))
            {
                return new ConsoleEmailSender(sp.GetRequiredService<ILogger<ConsoleEmailSender>>());
            }

            return new MailjetEmailSender(
                sp.GetRequiredService<IOptions<MailjetOptions>>(),
                sp.GetRequiredService<ILogger<MailjetEmailSender>>());
        });

        return services;
    }
}
