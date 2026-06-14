using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Agent.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddAgentApplication(this IServiceCollection services)
    {
        services.AddScoped<AgentChatService>();
        return services;
    }
}
