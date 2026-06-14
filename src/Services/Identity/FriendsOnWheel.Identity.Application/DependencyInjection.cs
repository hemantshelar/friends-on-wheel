using FriendsOnWheel.Identity.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Identity.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddIdentityApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        return services;
    }
}
