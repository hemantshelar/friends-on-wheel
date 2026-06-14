using FriendsOnWheel.Users.Application.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace FriendsOnWheel.Users.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddUsersApplication(this IServiceCollection services)
    {
        services.AddScoped<IUsersService, UsersService>();
        return services;
    }
}
