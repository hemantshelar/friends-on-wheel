using FriendsOnWheel.Contracts.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Contracts.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddFriendsOnWheelOptions(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<ConnectionStringsOptions>()
            .Bind(configuration.GetSection(ConnectionStringsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Optional per-service options — bind without startup validation
        services.AddOptions<GoogleAuthOptions>()
            .Bind(configuration.GetSection(GoogleAuthOptions.SectionName));

        services.AddOptions<ChatOptions>()
            .Bind(configuration.GetSection(ChatOptions.SectionName));

        services.AddOptions<MailjetOptions>()
            .Bind(configuration.GetSection(MailjetOptions.SectionName));

        services.AddOptions<GovernanceOptions>()
            .Bind(configuration.GetSection(GovernanceOptions.SectionName));

        return services;
    }
}
