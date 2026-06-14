using FriendsOnWheel.Events.Application;
using FriendsOnWheel.Events.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Events.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddEventsInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IEventsService, EventsService>();

        services.AddHttpClient<INotificationsClient, NotificationsClient>(client =>
        {
            client.BaseAddress = new Uri("https+http://notifications");
        });

        return services;
    }
}
