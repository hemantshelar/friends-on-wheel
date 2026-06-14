using FriendsOnWheel.Agent.Application.Abstractions;
using FriendsOnWheel.Agent.Infrastructure.Configuration;
using FriendsOnWheel.Agent.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Agent.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAgentInfrastructure(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddSingleton<IChatClientFactory, ChatClientFactory>();

        services.AddHttpClient<IUsersQueryService, UsersQueryService>(client =>
        {
            client.BaseAddress = new Uri("https+http://users");
        });

        services.AddHttpClient<IEventsQueryService, EventsQueryService>(client =>
        {
            client.BaseAddress = new Uri("https+http://events");
        });

        return services;
    }
}
