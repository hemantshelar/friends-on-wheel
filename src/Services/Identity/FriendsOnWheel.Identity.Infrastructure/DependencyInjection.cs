using FriendsOnWheel.Identity.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Identity.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        return services;
    }
}
